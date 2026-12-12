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

    #region Projection
    [Test]
    public void TreasureNames()
    {
        var names = inventory_.Items
            .OfType<Treasure>()
            .Select(t => t.Name);

        Assert.That(names, Is.EqualTo(new[] { "Dust", "Gold", "Gold", "Crown", "Diamant" }));
    }

    [Test]
    public void LegendaryTreasuresNameAndValue()
    {
        var legendaries = inventory_.Items
            .OfType<Treasure>()
            .Where(t => t.Rarity == TreasureRarity.Legendary)
            .Select(t => new { t.Name, t.Value });

        Assert.That(legendaries, Is.EqualTo(new[]
        {
            new { Name = "Crown", Value = 500 },
            new { Name = "Diamant", Value = 600 }
        }));
    }

    [Test]
    public void AllItemsOfSeveralInventories()
    {
        var treasure = new Treasure("Silver", 50, TreasureRarity.Common);
        var potion = new Potion(PotionKind.Healing, power: 1);
        var key = new Key();
        var inventories = new List<MyInventory>
        {
            NewInventory(treasure, potion),
            NewInventory(),
            NewInventory(key)
        };

        var items = inventories.SelectMany(i => i.Items);

        Assert.That(items, Is.EqualTo(new ICollectable[] { treasure, potion, key }));
    }

    [Test]
    public void DistinctItemTypeNames()
    {
        var typeNames = inventory_.ItemTypes
            .Select(t => t.Name)
            .Distinct();

        Assert.That(typeNames, Is.EqualTo(new[] { "Treasure", "Potion", "Weapon", "Key" }));
    }
    #endregion

    #region Tri
    [Test]
    public void TreasuresByDescendingValue()
    {
        var treasures = inventory_.Items
            .OfType<Treasure>()
            .OrderByDescending(t => t.Value);

        Assert.That(treasures.Select(t => t.Value), Is.EqualTo(new[] { 600, 500, 300, 100, 1 }));
    }

    [Test]
    public void TreasuresByRarityThenName()
    {
        inventory_.MoveItemFrom(new MyInventory(new Treasure("Bronze", 20, TreasureRarity.Common)));

        var treasures = inventory_.Items
            .OfType<Treasure>()
            .OrderBy(t => t.Rarity)
            .ThenBy(t => t.Name);

        Assert.That(treasures.Select(t => t.Name),
            Is.EqualTo(new[] { "Bronze", "Dust", "Gold", "Gold", "Crown", "Diamant" }));
    }

    [Test]
    public void WeaponsByDescendingDamageThenDurability()
    {
        inventory_.MoveItemFrom(new MyInventory(new Weapon("Axe", damage: 12, durability: 3, weight: 4)));

        var weapons = inventory_.Items
            .OfType<Weapon>()
            .OrderByDescending(w => w.Damage)
            .ThenBy(w => w.Durability);

        Assert.That(weapons.Select(w => w.Name),
            Is.EqualTo(new[] { "KungFuGloves", "Pistol", "Axe", "Sword" }));
    }

    [Test]
    public void ThreeMostValuableTreasures()
    {
        var treasures = inventory_.Items
            .OfType<Treasure>()
            .OrderByDescending(t => t.Value)
            .Take(3);

        Assert.That(treasures.Select(t => t.Value), Is.EqualTo(new[] { 600, 500, 300 }));
    }

    [Test]
    public void SecondLightestWeapon()
    {
        var weapon = inventory_.Items
            .OfType<Weapon>()
            .OrderBy(w => w.Weight)
            .Skip(1)
            .First();

        Assert.That(weapon.Name, Is.EqualTo("Sword"));
    }
    #endregion

    #region Agregation
    [Test]
    public void ItemCountByCategory()
    {
        var treasureCount = inventory_.Items.OfType<Treasure>().Count();
        var potionCount = inventory_.Items.OfType<Potion>().Count();
        var weaponCount = inventory_.Items.OfType<Weapon>().Count();

        using var all = Assert.EnterMultipleScope();
        Assert.That(treasureCount, Is.EqualTo(5));
        Assert.That(potionCount, Is.EqualTo(4));
        Assert.That(weaponCount, Is.EqualTo(3));
    }

    [Test]
    public void TotalTreasureValue()
    {
        var total = inventory_.Items
            .OfType<Treasure>()
            .Sum(t => t.Value);

        Assert.That(total, Is.EqualTo(1501));
    }

    private static double AverageCommonTreasureValue(MyInventory inventory) =>
        inventory.Items
            .OfType<Treasure>()
            .Where(t => t.Rarity == TreasureRarity.Common)
            .Select(t => t.Value)
            .DefaultIfEmpty(0)
            .Average();

    [Test]
    public void AverageValueOfCommonTreasures()
    {
        inventory_.MoveItemFrom(new MyInventory(new Treasure("Bronze", 20, TreasureRarity.Common)));

        Assert.That(AverageCommonTreasureValue(inventory_), Is.EqualTo(10.5));
    }

    [Test]
    public void AverageValueIsZeroWithoutCommonTreasure()
    {
        var inventory = NewInventory(new Treasure("Crown", 500, TreasureRarity.Legendary));

        Assert.That(AverageCommonTreasureValue(inventory), Is.Zero);
    }

    [Test]
    public void HeaviestWeightAndLeastDamagedWeapon()
    {
        var weapons = inventory_.Items.OfType<Weapon>();

        var maxWeight = weapons.Max(w => w.Weight);
        var leastDamaged = weapons.MaxBy(w => w.Durability)?.Name;

        using var all = Assert.EnterMultipleScope();
        Assert.That(maxWeight, Is.EqualTo(5));
        Assert.That(leastDamaged, Is.EqualTo("Sword"));
    }

    [Test]
    public void TotalDosesOfBeneficialPotions()
    {
        var doses = inventory_.Items
            .OfType<Potion>()
            .Where(p => !p.IsHarmful)
            .Sum(p => p.Doses);

        Assert.That(doses, Is.EqualTo(6));
    }

    [Test]
    public void TreasureNamesJoinedWithAggregate()
    {
        var names = inventory_.Items
            .OfType<Treasure>()
            .Select(t => t.Name);

        var joined = names.Aggregate((result, name) => $"{result}, {name}");

        using var all = Assert.EnterMultipleScope();
        Assert.That(joined, Is.EqualTo("Dust, Gold, Gold, Crown, Diamant"));
        Assert.That(joined, Is.EqualTo(string.Join(", ", names)));
    }
    #endregion

    #region Groupement
    [Test]
    public void TreasureCountByRarity()
    {
        var groups = inventory_.Items
            .OfType<Treasure>()
            .GroupBy(t => t.Rarity)
            .Select(g => new { Rarity = g.Key, Count = g.Count() });

        TestContext.Out.WriteLine(string.Join(Environment.NewLine, groups.Select(g => $"{g.Rarity} : {g.Count}")));

        Assert.That(groups, Is.EqualTo(new[]
        {
            new { Rarity = TreasureRarity.Common, Count = 1 },
            new { Rarity = TreasureRarity.Rare, Count = 2 },
            new { Rarity = TreasureRarity.Legendary, Count = 2 }
        }));
    }

    [Test]
    public void MaxPowerByPotionKind()
    {
        inventory_.MoveItemFrom(new MyInventory(new Potion(PotionKind.Healing, power: 8)));

        var maxPowers = inventory_.Items
            .OfType<Potion>()
            .ToLookup(p => p.Kind)
            .Select(g => new { Kind = g.Key, MaxPower = g.Max(p => p.Power) });

        Assert.That(maxPowers, Is.EqualTo(new[]
        {
            new { Kind = PotionKind.Healing, MaxPower = 8 },
            new { Kind = PotionKind.Strength, MaxPower = 7 },
            new { Kind = PotionKind.Speed, MaxPower = 4 },
            new { Kind = PotionKind.Poison, MaxPower = 9 }
        }));
    }

    [Test]
    public void ItemCountByType()
    {
        Dictionary<Type, int> counts = inventory_.Items
            .GroupBy(i => i.GetType())
            .ToDictionary(g => g.Key, g => g.Count());

        Assert.That(counts, Is.EqualTo(new Dictionary<Type, int>
        {
            [typeof(Treasure)] = 5,
            [typeof(Potion)] = 4,
            [typeof(Weapon)] = 3,
            [typeof(Key)] = 2
        }));
    }

    [Test]
    public void TreasureNamesAppearingSeveralTimes()
    {
        var names = inventory_.Items
            .OfType<Treasure>()
            .GroupBy(t => t.Name)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key);

        Assert.That(names, Is.EqualTo(new[] { "Gold" }));
    }

    [Test]
    public void TotalValueByRarityDescending()
    {
        var totals = inventory_.Items
            .OfType<Treasure>()
            .GroupBy(t => t.Rarity)
            .Select(g => new { Rarity = g.Key, Total = g.Sum(t => t.Value) })
            .OrderByDescending(g => g.Total);

        Assert.That(totals, Is.EqualTo(new[]
        {
            new { Rarity = TreasureRarity.Legendary, Total = 1100 },
            new { Rarity = TreasureRarity.Rare, Total = 400 },
            new { Rarity = TreasureRarity.Common, Total = 1 }
        }));
    }
    #endregion
}
