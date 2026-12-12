using Labyrinth.Items;

namespace LabyrinthTest.Items;

[TestFixture(Description = "Unit tests for Weapon")]
public class WeaponTest
{
    [Test]
    public void ConstructorKeepsValues()
    {
        var weapon = new Weapon("Sword", 12, 3, 2.5);

        using var all = Assert.EnterMultipleScope();
        Assert.That(weapon.Name, Is.EqualTo("Sword"));
        Assert.That(weapon.Damage, Is.EqualTo(12));
        Assert.That(weapon.Durability, Is.EqualTo(3));
        Assert.That(weapon.Weight, Is.EqualTo(2.5));
    }

    [Test]
    public void ConstructorAcceptsBrokenWeapon() =>
        Assert.That(new Weapon("KungFuGloves", 8, 0, 4).Durability, Is.Zero);

    [TestCase("")]
    [TestCase("   ")]
    [TestCase(null)]
    public void ConstructorThrowsOnEmptyName(string? name) =>
        Assert.Throws<ArgumentException>(() => new Weapon(name!, 12, 3, 2.5));

    [TestCase(0)]
    [TestCase(-5)]
    public void ConstructorThrowsOnDamageNotStrictlyPositive(int damage) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Weapon("Sword", damage, 3, 2.5));

    [Test]
    public void ConstructorThrowsOnNegativeDurability() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Weapon("Sword", 12, -1, 2.5));

    [TestCase(0.0)]
    [TestCase(-1.5)]
    public void ConstructorThrowsOnWeightNotStrictlyPositive(double weight) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Weapon("Sword", 12, 3, weight));

    [Test]
    public void UseReducesDurabilityByOne()
    {
        var weapon = new Weapon("Sword", 12, 3, 2.5);

        weapon.Use();

        Assert.That(weapon.Durability, Is.EqualTo(2));
    }

    [Test]
    public void UseThrowsWhenBroken()
    {
        var weapon = new Weapon("KungFuGloves", 8, 0, 4);

        using var all = Assert.EnterMultipleScope();
        Assert.Throws<InvalidOperationException>(weapon.Use);
        Assert.That(weapon.Durability, Is.Zero);
    }

}
