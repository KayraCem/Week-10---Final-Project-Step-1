using System;

namespace LanternTale
{
    // VERI SINIFI: fenerin sabit ozellikleri (adi, en fazla yag, adim basina yakilan yag, en genis isik).
    public class LanternStats
    {
        // private alanlar
        private readonly string name;
        private readonly int maxOil;
        private readonly int burnPerStep;
        private readonly int maxLightRadius;

        // sadece okunabilen property'ler
        public string Name { get { return name; } }
        public int MaxOil { get { return maxOil; } }
        public int BurnPerStep { get { return burnPerStep; } }
        public int MaxLightRadius { get { return maxLightRadius; } }

        // parametreli constructor (gecersiz degerler duzeltilir)
        public LanternStats(string name, int maxOil, int burnPerStep, int maxLightRadius)
        {
            this.name = string.IsNullOrWhiteSpace(name) ? "Fener" : name;
            this.maxOil = Math.Max(1, maxOil);
            this.burnPerStep = Math.Max(0, burnPerStep);
            this.maxLightRadius = Math.Max(1, maxLightRadius);
        }
    }
}
