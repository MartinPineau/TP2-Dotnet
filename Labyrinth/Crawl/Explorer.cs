using Labyrinth.Tiles;

namespace Labyrinth.Crawl;

public class Explorer(ICrawler crawler, Random? random = null)
{
    private readonly Random _random = random ?? Random.Shared;

    public bool GetOut(int maxIteration)
    {
        for (var i = 0; i < maxIteration; i++)
        { 
            if (crawler.FacingTile is Outside) return true;
            
            switch (_random.Next(3))
            {
                case (int)Move.Walk:
                    if (!crawler.FacingTile.IsTraversable) break;
                    crawler.Walk();
                    break;
                case (int)Move.TurnLeft :
                    crawler.Direction.TurnLeft();
                    break;
                case (int)Move.TurnRight :
                    crawler.Direction.TurnRight();
                    break;   
            }
        }

        return crawler.FacingTile is Outside;
    }
}