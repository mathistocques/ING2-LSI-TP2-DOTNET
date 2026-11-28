using Labyrinth.Crawl;
using Labyrinth.Tiles;

namespace Labyrinth {

    public class Explorer(ICrawler crawler, Random? random = null) {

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
                    }
                    break;
                case 1:
                    crawler.Direction.TurnLeft();
                    break;
                default:
                    crawler.Direction.TurnRight();
                    break;
            }
                nbMovement++;
            }
        }

        private readonly Random random_ = random ?? new Random();
    }
}