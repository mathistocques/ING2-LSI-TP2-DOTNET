using Labyrinth.Items;

namespace LabyrinthTest.Items;

[TestFixture(Description = "Unit tests for Potion")]
public class PotionTest
{
    [Test]
    public void ConstructorKeepsValues()
    {
        var potion = new Potion(PotionKind.Healing, 5, 3);

        using var all = Assert.EnterMultipleScope();
        Assert.That(potion.Kind, Is.EqualTo(PotionKind.Healing));
        Assert.That(potion.Power, Is.EqualTo(5));
        Assert.That(potion.Doses, Is.EqualTo(3));
    }

    [Test]
    public void ConstructorDefaultsToOneDose() =>
        Assert.That(new Potion(PotionKind.Speed, 2).Doses, Is.EqualTo(1));

    [TestCase(1)]
    [TestCase(10)]
    public void ConstructorAcceptsPowerBounds(int power) =>
        Assert.That(new Potion(PotionKind.Strength, power).Power, Is.EqualTo(power));

    [TestCase(0)]
    [TestCase(11)]
    [TestCase(-3)]
    public void ConstructorThrowsOnPowerOutOfRange(int power) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Potion(PotionKind.Healing, power));

    [TestCase(0)]
    [TestCase(-1)]
    public void ConstructorThrowsOnLessThanOneDose(int doses) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Potion(PotionKind.Healing, 5, doses));

    [Test]
    public void DrinkConsumesOneDose()
    {
        var potion = new Potion(PotionKind.Healing, 5, 2);

        potion.Drink();

        Assert.That(potion.Doses, Is.EqualTo(1));
    }

    [Test]
    public void DrinkThrowsWhenNoDoseLeft()
    {
        var potion = new Potion(PotionKind.Healing, 5);
        potion.Drink();

        using var all = Assert.EnterMultipleScope();
        Assert.Throws<InvalidOperationException>(potion.Drink);
        Assert.That(potion.Doses, Is.Zero);
    }

}
