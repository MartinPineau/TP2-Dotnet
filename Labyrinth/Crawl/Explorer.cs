using Labyrinth.Items;
using Labyrinth.Tiles;

namespace Labyrinth.Crawl;

public class Explorer(ICrawler crawler, Random? random = null)
{
    private readonly Random _random = random ?? Random.Shared;
    private readonly MyInventory _playerInventory = new();
    
    public event EventHandler<CrawlingEventArgs>? PositionChanged;
    protected virtual void OnPositionChanged(object? sender, CrawlingEventArgs e)
    {
        PositionChanged?.Invoke(sender, e);
    }
    
    public event EventHandler<CrawlingEventArgs>? DirectionChanged;
    protected virtual void OnDirectionChanged(object? sender, CrawlingEventArgs e)
    {
        DirectionChanged?.Invoke(sender, e);
    }

    public bool GetOut(int maxIteration)
    {
        for (var i = 0; i < maxIteration; i++)
        {
            var facingTile = crawler.FacingTile;
            if (facingTile is Outside) return true;
            
            switch (_random.Next(3))
            {
                case (int)Move.Walk:
                    if (facingTile is Door { IsLocked: true } door && _playerInventory.HasItems)
                    {
                        door.Open(_playerInventory);
                    }
                    
                    if (!facingTile.IsTraversable) break;
                    
                    _playerInventory.MoveAllItemsFrom(crawler.Walk());
                    
                    OnPositionChanged(this, new CrawlingEventArgs(crawler.X,crawler.Y, (Direction)crawler.Direction.Clone()));
                    break;
                case (int)Move.TurnLeft :
                    crawler.Direction.TurnLeft();
                    OnDirectionChanged(this, new CrawlingEventArgs(crawler.X,crawler.Y, (Direction)crawler.Direction.Clone()));
                    break;
                case (int)Move.TurnRight :
                    crawler.Direction.TurnRight();
                    OnDirectionChanged(this, new CrawlingEventArgs(crawler.X,crawler.Y, (Direction)crawler.Direction.Clone()));
                    break;   
            }
        }

        return crawler.FacingTile is Outside;
    }
}