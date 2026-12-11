using UnityEngine;

namespace LanternTale
{
    public class Shadow : MonoBehaviour
    {
        [SerializeField] private float chaseSpeed = 1.8f;
        [SerializeField] private float drainAmount = 20f;
        [SerializeField] private float noticeDistance = 6f; 

        private Transform target;
        private LanternBearer bearer;
        private Vector3 homePosition;

        private void Start()
        {
            homePosition = transform.position;
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                target = player.transform;
                bearer = player.GetComponent<LanternBearer>();
            }
        }

        private void Update()
        {
            if (bearer == null || !bearer.IsPlaying) return;

            Vector3 goal = homePosition;
            if (Vector3.Distance(transform.position, target.position) < noticeDistance)
            {
                goal = target.position;
            }
            goal.y = transform.position.y;
            transform.position = Vector3.MoveTowards(transform.position, goal, chaseSpeed * Time.deltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            LanternBearer hit = other.GetComponent<LanternBearer>();
            if (hit != null && hit.IsPlaying)
            {
                hit.LoseOil(drainAmount);
                transform.position = homePosition; 
            }
        }
    }
}
