using Labyrinth.Build;
using Labyrinth.Crawl;

var labyrinth = new Labyrinth.Labyrinth(new AsciiParser("""
                                                          +--+--------+
                                                          |           |
                                                          |  +--+--+  |
                                                          |     |k    |
                                                          +--+  |  +--+
                                                             |   x    |
                                                          +  +-------/|
                                                          |           |
                                                          +-----------+
                                                          """));
var crawler = labyrinth.NewCrawler();
var explorer = new Explorer(crawler);
Console.Clear(); 
Console.WriteLine(labyrinth);
Console.SetCursorPosition(crawler.X, crawler.Y);
Console.Write(crawler.Direction);
explorer.PositionChanged += (sender, eventArgs) =>
{
    //Console.WriteLine($"PositionChanged : x={eventArgs.X}, y={eventArgs.Y}");
    // one step back in the walking direction
    var formerX = eventArgs.X - eventArgs.Direction.DeltaX;
    var formerY = eventArgs.Y - eventArgs.Direction.DeltaY;

    Console.SetCursorPosition(formerX, formerY);
    Console.Write(labyrinth.TileCharAt(formerX, formerY));
    Console.SetCursorPosition(eventArgs.X, eventArgs.Y);
    Console.Write(eventArgs.Direction);
    //Thread.Sleep(50);
};
explorer.DirectionChanged += (sender, eventArgs) =>
{
    //Console.WriteLine($"DirectionChanged : {eventArgs.Direction}");
    Console.SetCursorPosition(eventArgs.X, eventArgs.Y);
    Console.Write(eventArgs.Direction);
    //Thread.Sleep(50);
};

var maxIter = 1000;
var gotOut = explorer.GetOut(maxIter);

Console.SetCursorPosition(0, labyrinth.Height);
Console.WriteLine(gotOut ? "Sortie trouvée !!!" : $"Pas de sortie trouvée après {maxIter} déplacements.");


