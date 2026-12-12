using Labyrinth.Items;

namespace LabyrinthTest.Items;

[TestFixture(Description = "Unit tests for Treasure")]
public class TreasureTest
{
    [Test]
    public void ConstructorKeepsValues()
    {
        var treasure = new Treasure("Gold", 250, TreasureRarity.Rare);

        using var all = Assert.EnterMultipleScope();
        Assert.That(treasure.Name, Is.EqualTo("Gold"));
        Assert.That(treasure.Value, Is.EqualTo(250));
        Assert.That(treasure.Rarity, Is.EqualTo(TreasureRarity.Rare));
    }

    [Test]
    public void ConstructorAcceptsValueOfOne() =>
        Assert.That(new Treasure("Dust", 1, TreasureRarity.Common).Value, Is.EqualTo(1));

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(int.MinValue)]
    public void ConstructorThrowsOnValueNotStrictlyPositive(int value) =>
        Assert.Throws<ArgumentException>(() => new Treasure("Gold", value, TreasureRarity.Rare));

    [TestCase("")]
    [TestCase("   ")]
    [TestCase(null)]
    public void ConstructorThrowsOnEmptyName(string? name) =>
        Assert.Throws<ArgumentException>(() => new Treasure(name!, 250, TreasureRarity.Rare));

}
