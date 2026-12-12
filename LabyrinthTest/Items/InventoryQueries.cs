using Labyrinth.Items;

namespace LabyrinthTest.Items;

[TestFixture(Description = "Linq queries on an inventory")]
public class InventoryQueries
{
    private MyInventory inventory_;

    [SetUp]
    public void CreateInventory() => inventory_ = NewInventory(
        new Treasure("Dust", 1, TreasureRarity.Common),
        new Treasure("Gold", 100, TreasureRarity.Rare),
        new Treasure("Gold", 300, TreasureRarity.Rare),
        new Treasure("Crown", 500, TreasureRarity.Legendary),
        new Treasure("Diamant", 600, TreasureRarity.Legendary),

        new Potion(PotionKind.Healing, power: 5, doses: 3),
        new Potion(PotionKind.Strength, power: 7, doses: 1),
        new Potion(PotionKind.Speed, power: 4, doses: 2),
        new Potion(PotionKind.Poison, power: 9, doses: 4),

        new Weapon("Sword", damage: 12, durability: 8, weight: 2.5),
        new Weapon("Pistol", damage: 20, durability: 6, weight: 5),
        new Weapon("KungFuGloves", damage: 1000, durability: 0, weight: 0.8),

        new Key(),
        new Key()
    );

    private static MyInventory NewInventory(params IEnumerable<ICollectable> items)
    {
        var inventory = new MyInventory();

        foreach (var item in items)
        {
            inventory.MoveItemFrom(new MyInventory(item));
        }
        return inventory;
    }

    [Test]
    public void InventoryContainsVariedItems()
    {
        var treasures = inventory_.Items.OfType<Treasure>();
        var potions = inventory_.Items.OfType<Potion>();
        var weapons = inventory_.Items.OfType<Weapon>();

        using var all = Assert.EnterMultipleScope();
        Assert.That(inventory_.Items.Count(), Is.EqualTo(14));

        Assert.That(treasures.Count(), Is.EqualTo(5));
        Assert.That(treasures.Select(t => t.Rarity).Distinct(), Is.EquivalentTo(Enum.GetValues<TreasureRarity>()));
        Assert.That(treasures.Select(t => t.Value), Is.Unique);
        Assert.That(treasures.Select(t => t.Name).Distinct().Count(), Is.EqualTo(4));

        Assert.That(potions.Select(p => p.Kind), Is.EquivalentTo(Enum.GetValues<PotionKind>()));

        Assert.That(weapons.Count(), Is.EqualTo(3));
        Assert.That(weapons.Count(w => w.IsBroken), Is.EqualTo(1));

        Assert.That(inventory_.Items.OfType<Key>().Count(), Is.EqualTo(2));
    }

    #region Filtrage
    [Test]
    public void AllTreasures()
    {
        var treasures = inventory_.Items.OfType<Treasure>();

        Assert.That(treasures.Select(t => t.Value), Is.EqualTo(new[] { 1, 100, 300, 500, 600 }));
    }

    [Test]
    public void TreasuresWorthMoreThan100()
    {
        var treasures = inventory_.Items
            .OfType<Treasure>()
            .Where(t => t.Value > 100);

        Assert.That(treasures.Select(t => t.Value), Is.EqualTo(new[] { 300, 500, 600 }));
    }

    [Test]
    public void UnbrokenWeaponsLighterThan5Kg()
    {
        var weapons = inventory_.Items
            .OfType<Weapon>()
            .Where(w => !w.IsBroken && w.Weight < 5);

        Assert.That(weapons.Select(w => w.Name), Is.EqualTo(new[] { "Sword" }));
    }

    [Test]
    public void BeneficialPotionsWithAtLeast2Doses()
    {
        var potions = inventory_.Items
            .OfType<Potion>()
            .Where(p => !p.IsHarmful && p.Doses >= 2);

        Assert.That(potions.Select(p => p.Kind), Is.EqualTo(new[] { PotionKind.Healing, PotionKind.Speed }));
    }
    #endregion
}
