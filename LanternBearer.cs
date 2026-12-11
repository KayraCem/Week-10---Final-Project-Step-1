using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace LanternTale
{
    [RequireComponent(typeof(Rigidbody))]
    public class LanternBearer : MonoBehaviour
    {
        [SerializeField] private string lanternName = "Eski Fener";
        [SerializeField] private float moveSpeed = 4f;
        [SerializeField] private float maxOil = 100f;
        [SerializeField] private float startOil = 60f;
        [SerializeField] private float burnPerSecond = 3f; 
        [SerializeField] private Light lanternLight;
        [SerializeField] private float minLightRange = 2f;
        [SerializeField] private float maxLightRange = 9f;

        private LanternStats stats;
        private Rigidbody body;
        private Vector3 moveInput;
        private float oil;
        private float survivedTime;
        private bool hasEscaped;

        public float Oil
        {
            get { return oil; }
            private set { oil = Mathf.Clamp(value, 0f, stats.MaxOil); }
        }

        public bool IsLit { get { return oil > 0f; } }
        public float OilPercent { get { return stats == null ? 0f : oil / stats.MaxOil; } }
        public bool IsPlaying { get { return IsLit && !hasEscaped; } }

        public bool HasEscaped { get { return hasEscaped; } }
        public float SurvivedTime { get { return survivedTime; } }
        public LanternStats Stats { get { return stats; } }

        private void Start()
        {
            stats = new LanternStats(lanternName, maxOil, burnPerSecond); 
            body = GetComponent<Rigidbody>();
            body.useGravity = false;
            body.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
            Oil = startOil; 
            survivedTime = 0f;
            hasEscaped = false;
            UpdateLight();
        }

        private void Update()
        {
            if (!IsPlaying)
            {
                moveInput = Vector3.zero;
                return;
            }

            moveInput = ReadMoveInput();
            Oil -= stats.BurnPerSecond * Time.deltaTime;
            survivedTime += Time.deltaTime;
            UpdateLight();
        }

        private void FixedUpdate()
        {
            if (body == null) return;
            Vector3 v = moveInput * moveSpeed;
#if UNITY_6000_0_OR_NEWER
            body.linearVelocity = v;
#else
            body.velocity = v;
#endif
        }

        public void LoseOil(float amount)
        {
            if (amount <= 0f || !IsPlaying) return;
            Oil -= amount;
            UpdateLight();
        }

        public void AddOil(float amount)
        {
            if (amount <= 0f || !IsPlaying) return;
            Oil += amount;
            UpdateLight();
        }

        public void Escape()
        {
            if (!IsPlaying) return;
            hasEscaped = true;
        }

        private void UpdateLight()
        {
            if (lanternLight == null) return;
            lanternLight.range = Mathf.Lerp(minLightRange, maxLightRange, OilPercent);
            lanternLight.enabled = IsLit;
        }

        private Vector3 ReadMoveInput()
        {
            float x = 0f;
            float z = 0f;
#if ENABLE_INPUT_SYSTEM
            Keyboard k = Keyboard.current;
            if (k != null)
            {
                if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1f;
                if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1f;
                if (k.sKey.isPressed || k.downArrowKey.isPressed) z -= 1f;
                if (k.wKey.isPressed || k.upArrowKey.isPressed) z += 1f;
            }
#else
            x = Input.GetAxisRaw("Horizontal");
            z = Input.GetAxisRaw("Vertical");
#endif
            Vector3 dir = new Vector3(x, 0f, z);
            return dir.sqrMagnitude > 1f ? dir.normalized : dir;
        }
    }
}
}
