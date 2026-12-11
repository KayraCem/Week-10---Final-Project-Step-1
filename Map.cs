using System;
using System.Collections.Generic;

namespace LanternTale
{
    public class Map
    {
        private readonly char[,] tiles;
        private readonly int width;
        private readonly int height;
        private Position playerStart;
        private Position exit;
        private readonly List<Position> shadowStarts = new List<Position>();
        private readonly List<Position> flaskStarts = new List<Position>();

        public Map(string[] rows)
        {
            if (rows == null || rows.Length == 0) throw new ArgumentException("Harita bos olamaz.");
            height = rows.Length;
            width = rows[0].Length;
            tiles = new char[width, height];

            for (int y = 0; y < height; y++)
            {
                if (rows[y].Length != width) throw new ArgumentException("Harita satirlari ayni uzunlukta olmali (satir " + y + ").");
                for (int x = 0; x < width; x++)
                {
                    char c = rows[y][x];
                    Position p = new Position(x, y);
                    switch (c)
                    {
                        case '@': playerStart = p; c = '.'; break;
                        case 'S': shadowStarts.Add(p); c = '.'; break;
                        case 'o': flaskStarts.Add(p); c = '.'; break;
                        case 'X': exit = p; c = '.'; break;
                    }
                    tiles[x, y] = c;
                }
            }
        }

        public int Width { get { return width; } }
        public int Height { get { return height; } }
        public Position PlayerStart { get { return playerStart; } }
        public Position Exit { get { return exit; } }
        public IReadOnlyList<Position> ShadowStarts { get { return shadowStarts; } }
        public IReadOnlyList<Position> FlaskStarts { get { return flaskStarts; } }

        public bool IsWalkable(Position p)
        {
            if (p.X < 0 || p.Y < 0 || p.X >= width || p.Y >= height) return false;
            return tiles[p.X, p.Y] != '#';
        }

        public char TileAt(Position p)
        {
            return tiles[p.X, p.Y];
        }
    }
}
