using Labyrinth.Build;
using Labyrinth.Crawl;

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
}
