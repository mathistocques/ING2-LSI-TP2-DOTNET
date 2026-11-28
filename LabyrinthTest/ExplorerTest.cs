using Labyrinth;
using Labyrinth.Build;
using Labyrinth.Crawl;
using Labyrinth.Tiles;

namespace LabyrinthTest;

[TestFixture(Description = "Explorateur tests")]
public class ExplorerTest
{
    private class FakeRandom(params int[] values) : Random
    {
        public int Calls { get; private set; }

        public override int Next(int maxValue) => values[Calls++ % values.Length];
    }

    private static ICrawler NewCrawler(string map) =>
        new Labyrinth.Labyrinth(new AsciiParser(map)).NewCrawler();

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
        var rnd = new FakeRandom(1);

        new Explorer(crawler, rnd).GetOut(3);

        using var all = Assert.EnterMultipleScope();
        Assert.That(rnd.Calls, Is.EqualTo(3));
        Assert.That(crawler.Direction, Is.EqualTo(Direction.East));
    }

    [Test]
    public void GetOutDoesNotWalkIntoAWall()
    {
        var crawler = NewCrawler("""
            +-+
            |x|
            +-+
            """);

        new Explorer(crawler, new FakeRandom(0)).GetOut(1);

        using var all = Assert.EnterMultipleScope();
        Assert.That(crawler.X, Is.EqualTo(1));
        Assert.That(crawler.Y, Is.EqualTo(1));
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
        var rnd = new FakeRandom(0);

        new Explorer(crawler, rnd).GetOut(10);

        using var all = Assert.EnterMultipleScope();
        Assert.That(rnd.Calls, Is.EqualTo(2));
        Assert.That(crawler.Y, Is.Zero);
        Assert.That(crawler.FacingTile, Is.TypeOf<Outside>());
    }
}
