using System;

namespace LanternTale
{
    public readonly struct Position
    {
        private readonly int x;
        private readonly int y;

        public int X { get { return x; } }
        public int Y { get { return y; } }

        public Position(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public Position Offset(int dx, int dy)
        {
            return new Position(x + dx, y + dy);
        }

        public int DistanceTo(Position other)
        {
            return Math.Abs(x - other.x) + Math.Abs(y - other.y);
        }

        public bool SameAs(Position other)
        {
            return x == other.x && y == other.y;
        }
    }
}
