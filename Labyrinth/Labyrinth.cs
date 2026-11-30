using Labyrinth.Build;
using Labyrinth.Crawl;
using Labyrinth.Tiles;
using System.Text;

namespace Labyrinth
{
    public partial class Labyrinth
    {
        /// <summary>
        /// Labyrinth with walls, doors and collectable items.
        /// </summary>
        /// <param name="builder">Builder used to create the labyrinth.</param>
        /// <exception cref="ArgumentException">Thrown when string argument reveals inconsistent map sizes or characters with no starting position.</exception>
        /// <exception cref="NotSupportedException">Thrown for multiple doors (resp. key locations) before key locations (resp. doors).</exception>
        public Labyrinth(IBuilder builder)
        {
            _startPosition = IBuilder.InvalidPosition;
            builder.StartPositionFound += (_, args) => _startPosition = (args.X, args.Y);
            _tiles = builder.Build();
            Width = _tiles.GetLength(0);
            Height = _tiles.GetLength(1);
            if (Width < 3 || Height < 3)
            {
                throw new ArgumentException("Labyrinth must be at least 3x3");
            }
            if (_startPosition == IBuilder.InvalidPosition)
            {
                throw new ArgumentException("Labyrinth must have at least one starting position marked with x");
            }
        }

        /// <summary>
        /// Labyrinth width (number of columns).
        /// </summary>
        public int Width { get; private init; }

        /// <summary>
        /// Labyrinth height (number of rows).
        /// </summary>
        public int Height { get; private init; }

        /// <summary>
        /// An ascii representation of the labyrinth.
        /// </summary>
        /// <returns>Formatted string</returns>
        public override string ToString() => ToString(_tiles);

        public static string ToString(Tile[,] tiles)
        {
            var res = new StringBuilder();

            for (int y = 0; y < tiles.GetLength(1); y++)
            {
                for (int x = 0; x < tiles.GetLength(0); x++)
                {
                    res.Append(ToChar(tiles[x, y]));
                }
                res.AppendLine();
            }
            return res.ToString();
        }

        public char TileCharAt(int x, int y) => ToChar(_tiles[x, y]);

        private static char ToChar(Tile tile) => tile switch
        {
            Room room when room.Pass().HasItem => 'k',
            Room => ' ',
            Wall => '#',
            Door { IsOpened: true } => 'O',
            Door => '/',
            _ => throw new NotSupportedException("Unknown tile type")
        };

        public ICrawler NewCrawler()
        {
            return new LabyrinthCrawler(
                    _startPosition.Item1,
                    _startPosition.Item2,
                    Direction.North,
                    TileAt
                );
        }

        private bool IsInside(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;

        private Tile TileAt(int x, int y) => IsInside(x, y) ? _tiles[x, y] : Outside.Singleton;

        private readonly Tile[,] _tiles;
        private (int, int) _startPosition;
    }
}