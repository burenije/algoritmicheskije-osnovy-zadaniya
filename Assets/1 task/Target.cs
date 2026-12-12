using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(Rigidbody))]
    public class Target : MonoBehaviour
    {
        private Rigidbody _rb;

        public float Mass { get; private set; }
        public float Radius { get; private set; }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        public void Init(float mass, float radius, Vector3 initialVelocity, float lifetime)
        {
            Mass = Mathf.Max(0.001f, mass);
            Radius = Mathf.Max(0.001f, radius);

            transform.localScale = Vector3.one * (2f * Radius);
            _rb.mass = Mass;
            _rb.drag = 0f;
            _rb.velocity = initialVelocity;
            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            Destroy(gameObject, lifetime); 
        }
    }
}