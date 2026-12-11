using UnityEngine;

namespace LanternTale
{
    public class LanternStats
    {
        private string name;
        private float maxOil;
        private float burnPerSecond;

        public string Name { get { return name; } }
        public float MaxOil { get { return maxOil; } }
        public float BurnPerSecond { get { return burnPerSecond; } }

        public LanternStats(string name, float maxOil, float burnPerSecond)
        {
            this.name = string.IsNullOrWhiteSpace(name) ? "Fener" : name;
            this.maxOil = Mathf.Max(1f, maxOil);
            this.burnPerSecond = Mathf.Max(0f, burnPerSecond);
        }
    }
}
