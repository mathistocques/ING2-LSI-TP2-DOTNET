using Labyrinth.Crawl;
using Labyrinth.Tiles;

namespace Labyrinth {

    public class Explorer(ICrawler crawler, Random? random = null) {

        public event EventHandler<CrawlingEventArgs>? PositionChanged;

        public event EventHandler<CrawlingEventArgs>? DirectionChanged;

        public void GetOut(int maxNumberOfMovement) {
            for (int movement = 0; movement < maxNumberOfMovement; movement++) {
                var facingTile = crawler.FacingTile;
                if (facingTile is Outside) {
                    return;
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
                        crawler.Walk();
                        PositionChanged?.Invoke(this, CurrentState());
                        break;
                }
            }
        }

        private CrawlingEventArgs CurrentState() =>
            new(crawler.X, crawler.Y, (Direction)crawler.Direction.Clone());

        private readonly Random random_ = random ?? new Random();
    }
}