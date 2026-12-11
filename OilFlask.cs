using System;

namespace LanternTale
{
   
    public class OilFlask : Entity
    {
        private readonly int oilAmount;

        public OilFlask(Position start, int oilAmount) : base(start)
        {
            this.oilAmount = Math.Max(0, oilAmount);
        }

        public int OilAmount { get { return oilAmount; } }

        public override char Symbol { get { return 'o'; } }

        public override string Touch(LanternBearer bearer)
        {
            bearer.AddOil(oilAmount);
            IsActive = false;
            return "Yağ şişesi buldun! +" + oilAmount + " yağ";
        }
    }
}
