using UnityEngine;

namespace LanternTale
{
    public class OilFlask : MonoBehaviour
    {
        [SerializeField] private float oilAmount = 25f;
        [SerializeField] private float spinSpeed = 90f;

        private void Update()
        {
            transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        }

        private void OnTriggerEnter(Collider other)
        {
            LanternBearer bearer = other.GetComponent<LanternBearer>();
            if (bearer != null && bearer.IsPlaying)
            {
                bearer.AddOil(oilAmount);
                Destroy(gameObject);
            }
        }
    }
}
