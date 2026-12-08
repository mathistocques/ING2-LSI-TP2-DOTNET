using Labyrinth.Crawl;
using Labyrinth.Items;
using Labyrinth.Tiles;

namespace Labyrinth {

    public class Explorer(ICrawler crawler, Random? random = null) {

        public event EventHandler<CrawlingEventArgs>? PositionChanged;

        public event EventHandler<CrawlingEventArgs>? DirectionChanged;
        public Inventory Inventory => inventory_;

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

        private void TryToOpen(Door door) => Enumerable.Range(0, inventory_.Items.Count()).Any(_ => door.Open(inventory_));

        private CrawlingEventArgs CurrentState() =>
            new(crawler.X, crawler.Y, (Direction)crawler.Direction.Clone());

        private readonly Random random_ = random ?? new Random();
        private readonly MyInventory inventory_ = new();
    }
}