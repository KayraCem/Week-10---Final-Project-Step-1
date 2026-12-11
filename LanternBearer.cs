using System;

namespace LanternTale
{
    public class LanternBearer
    {
        private readonly LanternStats stats;
        private Position position;
        private int oil;
        private int steps;

        public LanternBearer(LanternStats stats, Position start, int startOil)
        {
            this.stats = stats ?? throw new ArgumentNullException(nameof(stats));
            position = start;
            steps = 0;
            Oil = startOil; 
        }

        public LanternStats Stats { get { return stats; } }
        public Position Position { get { return position; } }
        public int Steps { get { return steps; } }

        public int Oil
        {
            get { return oil; }
            private set
            {
                if (value < 0) oil = 0;
                else if (value > stats.MaxOil) oil = stats.MaxOil;
                else oil = value;
            }
        }

        public bool IsLit { get { return oil > 0; } }

        public int LightRadius
        {
            get
            {
                if (!IsLit) return 0;
                return Math.Max(1, (int)Math.Ceiling((double)oil / stats.MaxOil * stats.MaxLightRadius));
            }
        }

        public void MoveTo(Position next)
        {
            if (!IsLit) return;
            position = next;
            steps++;
            Oil -= stats.BurnPerStep;
        }

        public void LoseOil(int amount)
        {
            if (amount <= 0 || !IsLit) return;
            Oil -= amount;
        }

        public void AddOil(int amount)
        {
            if (amount <= 0 || !IsLit) return;
            Oil += amount;
        }
    }
}
