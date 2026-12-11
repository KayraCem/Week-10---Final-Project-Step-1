using UnityEngine;

namespace LanternTale
{
    public class ExitGate : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            LanternBearer bearer = other.GetComponent<LanternBearer>();
            if (bearer != null)
            {
                bearer.Escape();
            }
        }
    }
}
