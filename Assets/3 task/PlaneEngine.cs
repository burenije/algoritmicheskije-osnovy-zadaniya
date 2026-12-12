using UnityEngine;

namespace SimulationCourse
{
    [DisallowMultipleComponent]
    public sealed class PlaneEngine : MonoBehaviour
    {
        [SerializeField, Range(2000f, 5000f)] private float maxThrust = 3500f;
        [SerializeField, Min(1f)] private float zeroThrustSpeed = 80f;
        [SerializeField, Min(0.01f)] private float throttleResponse = 2f;

        private Rigidbody body;
        private float actualThrottle;

        public float Throttle { get; set; }
        public float Thrust { get; private set; }

        private void Awake()
        {
            body = GetComponentInParent<Rigidbody>();
            if (body == null)
            {
                Debug.LogError("PlaneEngine requires a Rigidbody on the aircraft root.", this);
                enabled = false;
            }
        }

        private void FixedUpdate()
        {
            actualThrottle = Mathf.MoveTowards(actualThrottle, Mathf.Clamp01(Throttle),
                throttleResponse * Time.fixedDeltaTime);
            Vector3 forward = body.rotation * Vector3.forward;
            float forwardSpeed = Mathf.Max(0f, Vector3.Dot(body.velocity, forward));
            Thrust = maxThrust * actualThrottle * Mathf.Clamp01(1f - forwardSpeed / zeroThrustSpeed);
            body.AddForceAtPosition(forward * Thrust, transform.position, ForceMode.Force);
        }

        private void OnDisable()
        {
            actualThrottle = 0f;
            Thrust = 0f;
        }
    }
}
