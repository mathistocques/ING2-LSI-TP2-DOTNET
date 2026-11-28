using Labyrinth;
using Labyrinth.Build;
using Labyrinth.Crawl;

var labyrinth = new Labyrinth.Labyrinth(new AsciiParser("""
    +--+--------+
    |  /        |
    |  +--+--+  |
    |     |k    |
    +--+  |  +--+
       |k  x    |
    +  +-------/|
    |           |
    +-----------+
    """));
var crawler = labyrinth.NewCrawler();
var explorer = new Explorer(crawler);

Console.Clear();
Console.Write(labyrinth);
var bottom = Console.CursorTop;

var (lastX, lastY) = (crawler.X, crawler.Y);
Draw(crawler.X, crawler.Y, crawler.Direction);

explorer.PositionChanged += (_, e) => Draw(e.X, e.Y, e.Direction);
explorer.DirectionChanged += (_, e) => Draw(e.X, e.Y, e.Direction);

explorer.GetOut(1000);
Console.SetCursorPosition(0, bottom);

void Draw(int x, int y, Direction direction)
{
    Console.SetCursorPosition(lastX, lastY);
    Console.Write(' ');
    Console.SetCursorPosition(x, y);
    Console.Write(Symbol(direction));
    (lastX, lastY) = (x, y);
    Thread.Sleep(30);
}

static char Symbol(Direction d) => d switch
{
    { DeltaY: -1 } => '^',
    { DeltaX: 1 } => '>',
    { DeltaY: 1 } => 'v',
    _ => '<'
};
