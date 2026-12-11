namespace LanternTale
{
    public abstract class Entity
    {
        private Position position;
        private bool isActive;

        protected Entity(Position start)
        {
            position = start;
            isActive = true;
        }

        public Position Position
        {
            get { return position; }
            protected set { position = value; }
        }

        public bool IsActive
        {
            get { return isActive; }
            protected set { isActive = value; }
        }

        public abstract char Symbol { get; }

        public abstract string Touch(LanternBearer bearer);
        public virtual void TakeTurn(Map map, LanternBearer bearer, int turn)
        {
        }
    }
}
