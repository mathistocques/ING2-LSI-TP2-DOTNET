using Labyrinth.Items;

namespace LabyrinthTest.Items;

[TestFixture(Description = "Unit tests for Treasure")]
public class TreasureTest
{
    [Test]
    public void ConstructorKeepsValues()
    {
        var treasure = new Treasure("Rubis", 250, TreasureRarity.Rare);

        using var all = Assert.EnterMultipleScope();
        Assert.That(treasure.Name, Is.EqualTo("Rubis"));
        Assert.That(treasure.Value, Is.EqualTo(250));
        Assert.That(treasure.Rarity, Is.EqualTo(TreasureRarity.Rare));
    }

    [Test]
    public void ConstructorAcceptsValueOfOne() =>
        Assert.That(new Treasure("Pièce d'or", 1, TreasureRarity.Common).Value, Is.EqualTo(1));

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(int.MinValue)]
    public void ConstructorThrowsOnValueNotStrictlyPositive(int value) =>
        Assert.Throws<ArgumentException>(() => new Treasure("Rubis", value, TreasureRarity.Rare));

    [TestCase("")]
    [TestCase("   ")]
    [TestCase(null)]
    public void ConstructorThrowsOnEmptyName(string? name) =>
        Assert.Throws<ArgumentException>(() => new Treasure(name!, 250, TreasureRarity.Rare));

}
