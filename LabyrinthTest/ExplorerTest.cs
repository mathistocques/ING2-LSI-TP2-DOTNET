using Labyrinth;
using Labyrinth.Build;
using Labyrinth.Crawl;
using Labyrinth.Items;
using Labyrinth.Tiles;

namespace LabyrinthTest;

[TestFixture(Description = "Explorateur tests")]
public class ExplorerTest
{
    private class FakeRandom(params int[] values) : Random
    {
        public int Calls { get; private set; }

        public override int Next(int maxValue) => values[Calls++ % values.Length] % maxValue;
    }

    private static ICrawler NewCrawler(string map) =>
        new Labyrinth.Labyrinth(new AsciiParser(map)).NewCrawler();

    private static (List<CrawlingEventArgs> Positions, List<CrawlingEventArgs> Directions) Record(Explorer explorer)
    {
        var (positions, directions) = (new List<CrawlingEventArgs>(), new List<CrawlingEventArgs>());
        explorer.PositionChanged += (_, e) => positions.Add(e);
        explorer.DirectionChanged += (_, e) => directions.Add(e);
        return (positions, directions);
    }

    [Test]
    public void GetOutDoesNothingWhenAlreadyFacingOutside()
    {
        var crawler = NewCrawler("""
            +x+
            | |
            +-+
            """);
        var rnd = new FakeRandom(0);

        new Explorer(crawler, rnd).GetOut(10);

        Assert.That(rnd.Calls, Is.Zero);
    }

    [Test]
    public void GetOutStopsAfterNMovements()
    {
        var crawler = NewCrawler("""
            +-+
            |x|
            +-+
            """);
        var explorer = new Explorer(crawler, new FakeRandom(0));
        var (positions, directions) = Record(explorer);

        explorer.GetOut(3);

        using var all = Assert.EnterMultipleScope();
        Assert.That(positions, Is.Empty);
        Assert.That(directions.Select(e => e.Direction),
            Is.EqualTo(new[] { Direction.West, Direction.South, Direction.East }));
        Assert.That(directions.Select(e => (e.X, e.Y)), Is.All.EqualTo((1, 1)));
    }

    [Test]
    public void GetOutDoesNotWalkIntoAWall()
    {
        var crawler = NewCrawler("""
            +-+
            |x|
            +-+
            """);

        var explorer = new Explorer(crawler, new FakeRandom(2));
        var (positions, directions) = Record(explorer);

        explorer.GetOut(1);

        using var all = Assert.EnterMultipleScope();
        Assert.That(positions, Is.Empty);
        Assert.That(directions.Select(e => e.Direction), Is.EqualTo(new[] { Direction.West }));
    }

    [Test]
    public void GetOutWalksUntilFacingOutside()
    {
        var crawler = NewCrawler("""
            + +
            | |
            |x|
            +-+
            """);
        var explorer = new Explorer(crawler, new FakeRandom(2));
        var (positions, directions) = Record(explorer);

        explorer.GetOut(10);

        using var all = Assert.EnterMultipleScope();
        Assert.That(positions.Select(e => (e.X, e.Y)), Is.EqualTo(new[] { (1, 1), (1, 0) }));
        Assert.That(positions.Select(e => e.Direction), Is.All.EqualTo(Direction.North));
        Assert.That(directions, Is.Empty);
        Assert.That(crawler.FacingTile, Is.TypeOf<Outside>());
    }

    [Test]
    public void GetOutCollectsTheItemsOfVisitedRooms()
    {
        var crawler = NewCrawler("""
            +/+
            |k|
            |x|
            +-+
            """);
        crawler.FacingTile.Pass().MoveItemFrom(new MyInventory(new Treasure("Gold", 100, TreasureRarity.Rare)));
        var explorer = new Explorer(crawler, new FakeRandom(2));

        explorer.GetOut(1);

        Assert.That(explorer.Inventory.ItemTypes, Is.EqualTo(new[] { typeof(Key), typeof(Treasure) }));
    }

    [Test]
    public void GetOutTriesTheCollectedKeysUntilTheDoorOpens()
    {
        var crawler = NewCrawler("""
            +/+
            |k|
            |x|
            +-+
            """);
        var explorer = new Explorer(crawler, new FakeRandom(2));
        explorer.Inventory.MoveItemFrom(new MyInventory(new Treasure("Gold", 100, TreasureRarity.Rare)));
        explorer.Inventory.MoveItemFrom(new MyInventory(new Key()));
        var (positions, directions) = Record(explorer);

        explorer.GetOut(10);

        using var all = Assert.EnterMultipleScope();
        Assert.That(positions.Select(e => (e.X, e.Y)), Is.EqualTo(new[] { (1, 1), (1, 0) }));
        Assert.That(directions, Is.Empty);
        Assert.That(crawler.FacingTile, Is.TypeOf<Outside>());
        Assert.That(explorer.Inventory.ItemTypes, Is.EqualTo(new[] { typeof(Treasure), typeof(Key) }));
    }
}
