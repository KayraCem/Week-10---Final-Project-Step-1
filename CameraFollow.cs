using UnityEngine;

namespace LanternTale
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float height = 16f;
        [SerializeField] private float smooth = 5f;

        private void Start()
        {
            transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 wanted = new Vector3(target.position.x, target.position.y + height, target.position.z);
            transform.position = Vector3.Lerp(transform.position, wanted, smooth * Time.deltaTime);
        }
    }
}
