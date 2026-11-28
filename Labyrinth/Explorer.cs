using Labyrinth.Crawl;
using Labyrinth.Tiles;

namespace Labyrinth {

    public class Explorer(ICrawler crawler, Random? random = null) {

        public event EventHandler<CrawlingEventArgs>? PositionChanged;

        public event EventHandler<CrawlingEventArgs>? DirectionChanged;

        public void GetOut(int maxNumberOfMovement) {
            int nbMovement = 0;
            while(nbMovement<maxNumberOfMovement) {
                if(crawler.FacingTile is Outside) {
                    break;
                }

                switch (random_.Next(3)) {
                case 0 :
                    if(crawler.FacingTile.IsTraversable) {
                        crawler.Walk();
                        PositionChanged?.Invoke(this, CurrentState());
                    }
                    break;
                case 1:
                    crawler.Direction.TurnLeft();
                    DirectionChanged?.Invoke(this, CurrentState());
                    break;
                default:
                    crawler.Direction.TurnRight();
                    DirectionChanged?.Invoke(this, CurrentState());
                    break;
            }
                nbMovement++;
            }
        }

        private CrawlingEventArgs CurrentState() =>
            new(crawler.X, crawler.Y, (Direction)crawler.Direction.Clone());

        private readonly Random random_ = random ?? new Random();
    }
}