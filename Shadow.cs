using System;

namespace LanternTale
{
    public class Shadow : Entity
    {
        private readonly Position home;
        private readonly int drainAmount;
        private readonly int noticeDistance;
        private readonly int moveEveryTurns;

        public Shadow(Position start, int drainAmount, int noticeDistance, int moveEveryTurns) : base(start)
        {
            home = start;
            this.drainAmount = Math.Max(0, drainAmount);
            this.noticeDistance = Math.Max(1, noticeDistance);
            this.moveEveryTurns = Math.Max(1, moveEveryTurns);
        }

        public int DrainAmount { get { return drainAmount; } }

        public override char Symbol { get { return 'S'; } }

        public override string Touch(LanternBearer bearer)
        {
            bearer.LoseOil(drainAmount);
            Position = home;
            return "Bir gölge feneri emdi! -" + drainAmount + " yağ";
        }

        public override void TakeTurn(Map map, LanternBearer bearer, int turn)
        {
            if (!bearer.IsLit) return;
            if (turn % moveEveryTurns != 0) return; 
            if (Position.DistanceTo(bearer.Position) > noticeDistance) return;

            int dx = Math.Sign(bearer.Position.X - Position.X);
            int dy = Math.Sign(bearer.Position.Y - Position.Y);
            bool horizontalFirst = Math.Abs(bearer.Position.X - Position.X) >= Math.Abs(bearer.Position.Y - Position.Y);

            Position first = horizontalFirst ? Position.Offset(dx, 0) : Position.Offset(0, dy);
            Position second = horizontalFirst ? Position.Offset(0, dy) : Position.Offset(dx, 0);

            if (!first.SameAs(Position) && map.IsWalkable(first)) Position = first;
            else if (!second.SameAs(Position) && map.IsWalkable(second)) Position = second;
        }
    }
}
