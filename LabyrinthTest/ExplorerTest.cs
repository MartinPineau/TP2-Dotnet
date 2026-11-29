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

        var result = explorer.GetOut(10);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(crawler.X, Is.EqualTo(1));
        Assert.That(crawler.Y, Is.EqualTo(0));
        Assert.That(crawler.Direction, Is.EqualTo(Direction.North));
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

        var result = explorer.GetOut(10);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(crawler.X, Is.EqualTo(1));
        Assert.That(crawler.Y, Is.EqualTo(0));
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

        var result = explorer.GetOut(1);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(crawler.X, Is.EqualTo(1));
        Assert.That(crawler.Y, Is.EqualTo(0));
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

        var result = explorer.GetOut(10);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(crawler.Direction, Is.EqualTo(Direction.West));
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

        var result = explorer.GetOut(10);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(crawler.Direction, Is.EqualTo(Direction.East));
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

        var result = explorer.GetOut(3);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.False);
        Assert.That(crawler.Direction, Is.EqualTo(Direction.West));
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

        var result = false;
        Assert.DoesNotThrow(() => result = explorer.GetOut(3));

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.False);
        Assert.That(crawler.X, Is.EqualTo(1));
        Assert.That(crawler.Y, Is.EqualTo(1));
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

        var result = explorer.GetOut(10);

        using var all = Assert.EnterMultipleScope();
        Assert.That(result, Is.True);
        Assert.That(crawler.Direction, Is.EqualTo(Direction.West));
    }
}
