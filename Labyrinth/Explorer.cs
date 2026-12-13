using Labyrinth.Crawl;
using Labyrinth.Items;
using Labyrinth.Tiles;

namespace Labyrinth {

    /// <summary>
    /// Explorer moving randomly in the labyrinth to get out of it.
    /// </summary>
    /// <param name="crawler">Crawler used to move in the labyrinth.</param>
    /// <param name="random">Random generator for the moves (a new one by default).</param>
    public class Explorer(ICrawler crawler, Random? random = null) {

        /// <summary>
        /// Raised after each walk.
        /// </summary>
        public event EventHandler<CrawlingEventArgs>? PositionChanged;

        /// <summary>
        /// Raised after each turn.
        /// </summary>
        public event EventHandler<CrawlingEventArgs>? DirectionChanged;

        /// <summary>
        /// Items collected by the explorer.
        /// </summary>
        public Inventory Inventory => inventory_;

        /// <summary>
        /// Moves randomly until facing the outside, collecting the items of the visited rooms
        /// and trying the collected keys on locked doors.
        /// </summary>
        /// <param name="maxNumberOfMovement">Maximum number of turns and walks.</param>
        public void GetOut(int maxNumberOfMovement) {
            for (int movement = 0; movement < maxNumberOfMovement; movement++) {
                var facingTile = crawler.FacingTile;
                if (facingTile is Outside) {
                    return;
                }
                if (facingTile is Door { IsLocked: true } door) {
                    TryToOpen(door);
                }

                switch (random_.Next(facingTile.IsTraversable ? 3 : 2)) {
                    case 0:
                        crawler.Direction.TurnLeft();
                        DirectionChanged?.Invoke(this, CurrentState());
                        break;
                    case 1:
                        crawler.Direction.TurnRight();
                        DirectionChanged?.Invoke(this, CurrentState());
                        break;
                    case 2:
                        var tileInventory = crawler.Walk();
                        // pas les portes, sinon on reprend la clé et elle se referme
                        if (facingTile is Room) {
                            Collect(tileInventory);
                        }
                        PositionChanged?.Invoke(this, CurrentState());
                        break;
                }
            }
        }

        private void Collect(Inventory tileInventory) {
            while (tileInventory.HasItems) {
                inventory_.MoveItemFrom(tileInventory);
            }
        }

        // copie + IndexOf car Open remet les mauvaises clés à la fin (les index bougent)
        private void TryToOpen(Door door) =>
            inventory_.Items.OfType<Key>().ToList()
                .Any(key => door.Open(inventory_, inventory_.Items.ToList().IndexOf(key)));

        private CrawlingEventArgs CurrentState() =>
            new(crawler.X, crawler.Y, (Direction)crawler.Direction.Clone());

        private readonly Random random_ = random ?? new Random();
        private readonly MyInventory inventory_ = new();
    }
}