using Labyrinth.Build;
using Labyrinth.Crawl;
using Labyrinth.Tiles;

namespace LabyrinthTest.Crawl;

[TestFixture(Description = "Random exploration of the labyrinth, with a deterministic random generator")]
public class ExplorerTest
{

    // new Random generator returning the given moves in order to be deterministic (throws when they run out)
    private class FakeRandom(params Move[] moves) : Random
    {
        private int _next;

        public override int Next() => (int)moves[_next++];
        public override int Next(int maxValue) => Next();
        public override int Next(int minValue, int maxValue) => Next();
    }

    // records the arguments of every PositionChanged and DirectionChanged raised by the explorer
    private class EventRecorder
    {
        public List<(int X, int Y, Direction Direction)> Positions { get; } = [];
        public List<(int X, int Y, Direction Direction)> Directions { get; } = [];

        public EventRecorder(Explorer explorer)
        {
            explorer.PositionChanged += (sender, e) =>
            {
                Assert.That(sender, Is.SameAs(explorer));
                Positions.Add((e.X, e.Y, e.Direction));
            };
            explorer.DirectionChanged += (sender, e) =>
            {
                Assert.That(sender, Is.SameAs(explorer));
                Directions.Add((e.X, e.Y, e.Direction));
            };
        }
    }

    private static ICrawler NewCrawler(string map) =>
        new Labyrinth.Labyrinth(new AsciiParser(map)).NewCrawler();

    [Test]
    public void GetOutWhenAlreadyFacingOutsideReturnsTrueWithoutMoving()
    {
        var crawler = NewCrawler("""
            +x+
            | |
            +-+
            """);
        var explorer = new Explorer(crawler, new FakeRandom());
        var events = new EventRecorder(explorer);

        var result = explorer.GetOut(10);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(crawler.X, Is.EqualTo(1));
        Assert.That(crawler.Y, Is.EqualTo(0));
        Assert.That(crawler.Direction, Is.EqualTo(Direction.North));
        Assert.That(events.Positions, Is.Empty);
        Assert.That(events.Directions, Is.Empty);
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
        var explorer = new Explorer(crawler, new FakeRandom(Move.Walk, Move.Walk));
        var events = new EventRecorder(explorer);

        var result = explorer.GetOut(10);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(crawler.X, Is.EqualTo(1));
        Assert.That(crawler.Y, Is.EqualTo(0));
        Assert.That(events.Positions, Is.EqualTo(new[]
        {
            (1, 1, Direction.North),
            (1, 0, Direction.North)
        }));
        Assert.That(events.Directions, Is.Empty);
    }

    [Test]
    public void GetOutReturnsTrueWhenLastAllowedMoveFacesOutside()
    {
        var crawler = NewCrawler("""
            + +
            |x|
            +-+
            """);
        var explorer = new Explorer(crawler, new FakeRandom(Move.Walk));
        var events = new EventRecorder(explorer);

        var result = explorer.GetOut(1);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(crawler.X, Is.EqualTo(1));
        Assert.That(crawler.Y, Is.EqualTo(0));
        Assert.That(events.Positions, Is.EqualTo(new[] { (1, 0, Direction.North) }));
        Assert.That(events.Directions, Is.Empty);
    }

    [Test]
    public void GetOutTurnsLeftUntilFacingOutside()
    {
        var crawler = NewCrawler("""
            +-+
            x |
            +-+
            """);
        var explorer = new Explorer(crawler, new FakeRandom(Move.TurnLeft));
        var events = new EventRecorder(explorer);

        var result = explorer.GetOut(10);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(crawler.Direction, Is.EqualTo(Direction.West));
        Assert.That(events.Positions, Is.Empty);
        Assert.That(events.Directions, Is.EqualTo(new[] { (0, 1, Direction.West) }));
    }

    [Test]
    public void GetOutTurnsRightUntilFacingOutside()
    {
        var crawler = NewCrawler("""
            +-+
            | x
            +-+
            """);
        var explorer = new Explorer(crawler, new FakeRandom(Move.TurnRight));
        var events = new EventRecorder(explorer);

        var result = explorer.GetOut(10);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(crawler.Direction, Is.EqualTo(Direction.East));
        Assert.That(events.Positions, Is.Empty);
        Assert.That(events.Directions, Is.EqualTo(new[] { (2, 1, Direction.East) }));
    }

    [Test]
    public void GetOutStopsAfterNMovesAndReturnsFalse()
    {
        var crawler = NewCrawler("""
            +-+
            |x|
            +-+
            """);
        var explorer = new Explorer(crawler,
            new FakeRandom(Move.TurnRight, Move.TurnRight, Move.TurnRight, Move.TurnRight));
        var events = new EventRecorder(explorer);

        var result = explorer.GetOut(3);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.False);
        Assert.That(crawler.Direction, Is.EqualTo(Direction.West));
        Assert.That(events.Positions, Is.Empty);
        Assert.That(events.Directions, Is.EqualTo(new[]
        {
            (1, 1, Direction.East),
            (1, 1, Direction.South),
            (1, 1, Direction.West)
        }));
    }

    [Test]
    public void GetOutDoesNotWalkIntoAWall()
    {
        var crawler = NewCrawler("""
            +-+
            |x|
            +-+
            """);
        var explorer = new Explorer(crawler, new FakeRandom(Move.Walk, Move.Walk, Move.Walk));
        var events = new EventRecorder(explorer);

        var result = false;
        Assert.DoesNotThrow(() => result = explorer.GetOut(3));

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.False);
        Assert.That(crawler.X, Is.EqualTo(1));
        Assert.That(crawler.Y, Is.EqualTo(1));
        Assert.That(events.Positions, Is.Empty);
        Assert.That(events.Directions, Is.Empty);
    }

    [Test]
    public void GetOutKeepsExploringAfterAWalkBlockedByAWall()
    {
        var crawler = NewCrawler("""
            +-+
            x |
            +-+
            """);
        var explorer = new Explorer(crawler, new FakeRandom(Move.Walk, Move.TurnLeft));
        var events = new EventRecorder(explorer);

        var result = explorer.GetOut(10);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(crawler.Direction, Is.EqualTo(Direction.West));
        Assert.That(events.Positions, Is.Empty);
        Assert.That(events.Directions, Is.EqualTo(new[] { (0, 1, Direction.West) }));
    }

    [Test]
    public void GetOutPicksUpAKeyAndOpensTheDoorWithIt()
    {
        var crawler = NewCrawler("""
            +/+
            | |
            |k|
            |x|
            +-+
            """);
        var explorer = new Explorer(crawler, new FakeRandom(Move.Walk, Move.Walk, Move.Walk));
        var events = new EventRecorder(explorer);

        var result = explorer.GetOut(3);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(crawler.X, Is.EqualTo(1));
        Assert.That(crawler.Y, Is.EqualTo(0));
        Assert.That(events.Positions, Is.EqualTo(new[]
        {
            (1, 2, Direction.North),
            (1, 1, Direction.North),
            (1, 0, Direction.North)
        }));
        Assert.That(events.Directions, Is.Empty);
    }

    [Test]
    public void GetOutDoesNotPassALockedDoorWithoutAKey()
    {
        var crawler = NewCrawler("""
            +/+
            |x|
            |k|
            +-+
            """);
        var explorer = new Explorer(crawler, new FakeRandom(Move.Walk, Move.Walk));
        var events = new EventRecorder(explorer);

        var result = false;
        Assert.DoesNotThrow(() => result = explorer.GetOut(2));

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.False);
        Assert.That(crawler.X, Is.EqualTo(1));
        Assert.That(crawler.Y, Is.EqualTo(1));
        Assert.That(crawler.FacingTile, Is.TypeOf<Door>());
        Assert.That(((Door)crawler.FacingTile).IsLocked, Is.True);
        Assert.That(events.Positions, Is.Empty);
    }

    [Test]
    public void GetOutKeepsAWrongKeyAndOpensTheMatchingDoorLater()
    {
        // keys are matched to doors by the parser: (1,1) opens (3,3), (3,1) opens (1,3)
        var crawler = NewCrawler("""
            +---+
            |k k|
            | x |
            +/-/+
            """);
        var explorer = new Explorer(crawler, new FakeRandom(
            Move.Walk,      // (2,1)
            Move.TurnLeft,              // west
            Move.Walk,                  // (1,1): picks up the key of door (3,3)
            Move.TurnLeft,              // south
            Move.Walk,                  // (1,2)
            Move.Walk,                  // door (1,3) does not open with this key: stays at (1,2)
            Move.TurnLeft,              // east
            Move.Walk,                  // (2,2)
            Move.Walk,                  // (3,2)
            Move.TurnRight,             // south
            Move.Walk));                // opens door (3,3) and passes through it
        var events = new EventRecorder(explorer);

        var result = explorer.GetOut(11);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(crawler.X, Is.EqualTo(3));
        Assert.That(crawler.Y, Is.EqualTo(3));
        Assert.That(events.Positions, Is.EqualTo(new[]
        {
            (2, 1, Direction.North),
            (1, 1, Direction.West),
            (1, 2, Direction.South),
            (2, 2, Direction.East),
            (3, 2, Direction.East),
            (3, 3, Direction.South)
        }));
        Assert.That(events.Directions, Is.EqualTo(new[]
        {
            (2, 1, Direction.West),
            (1, 1, Direction.South),
            (1, 2, Direction.East),
            (3, 2, Direction.South)
        }));
    }

    [Test]
    public void GetOutLeavesTheDoorOpenedAfterPassingThroughIt()
    {
        var crawler = NewCrawler("""
            +-+
            | |
            |/|
            |k|
            |x|
            +-+
            """);
        var explorer = new Explorer(crawler, new FakeRandom(
            Move.Walk,      // (1,3): picks up the key
            Move.Walk,                  // opens door (1,2) and passes through it
            Move.Walk,                  // (1,1)
            Move.TurnLeft,              // west
            Move.TurnLeft));            // south: facing the door again

        explorer.GetOut(5);

        using var all = Assert.EnterMultipleScope();
        Assert.That(crawler.X, Is.EqualTo(1));
        Assert.That(crawler.Y, Is.EqualTo(1));
        Assert.That(crawler.FacingTile, Is.TypeOf<Door>());
        Assert.That(((Door)crawler.FacingTile).IsOpened, Is.True);
    }

    [Test]
    public void GetOutCollectsEveryKeyInARoomAndOpensBothDoors()
    {
        var firstDoor = new Door();
        var secondDoor = new Door();
        var room = new Room();
        var roomInventory = room.Pass();
        secondDoor.LockAndTakeKey(roomInventory);
        firstDoor.LockAndTakeKey(roomInventory);

        Tile[] tiles = [secondDoor, firstDoor, room, new Room()];
        var crawler = new LabyrinthCrawler(
            0, tiles.Length - 1, Direction.North, (_, y) => y < 0 ? Outside.Singleton : tiles[y]);
        var explorer = new Explorer(crawler, new FakeRandom(Move.Walk, Move.Walk, Move.Walk));
        var events = new EventRecorder(explorer);

        var result = explorer.GetOut(3);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(roomInventory.Items, Is.Empty);
        Assert.That(firstDoor.IsOpened, Is.True);
        Assert.That(secondDoor.IsOpened, Is.True);
        Assert.That(events.Positions, Is.EqualTo(new[]
        {
            (0, 2, Direction.North),
            (0, 1, Direction.North),
            (0, 0, Direction.North)
        }));
    }
}
