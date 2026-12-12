using UnityEngine;

namespace SimulationCourse
{
    [DisallowMultipleComponent]
    public sealed class AeroSurface : MonoBehaviour
    {
        private const float AirDensity = 1.225f;

        [SerializeField, Min(0.01f)] private float area = 8f;
        [SerializeField, Min(0f)] private float liftSlope = 5f;
        [SerializeField] private float zeroLiftAngle = -3f;
        [SerializeField] private float incidence;
        [SerializeField, Range(1f, 40f)] private float stallAngle = 15f;
        [SerializeField, Min(0f)] private float baseDrag = 0.022f;
        [SerializeField, Min(0f)] private float inducedDrag = 0.055f;
        [SerializeField, Min(0f)] private float stallDrag = 0.62f;
        [SerializeField, Range(0f, 30f)] private float controlAuthority = 7f;

        private Rigidbody body;

        public float Deflection { get; set; }
        public float AngleOfAttack { get; private set; }
        public float StallDepth { get; private set; }

        private void Awake()
        {
            body = GetComponentInParent<Rigidbody>();
            if (body == null)
            {
                Debug.LogError("AeroSurface requires a Rigidbody on the aircraft root.", this);
                enabled = false;
            }
        }

        private void FixedUpdate()
        {
            Vector3 position = transform.position;
            Vector3 velocity = body.GetPointVelocity(position);
            float speedSquared = velocity.sqrMagnitude;
            if (speedSquared < 0.01f)
            {
                AngleOfAttack = 0f;
                StallDepth = 0f;
                return;
            }

            Vector3 localVelocity = transform.InverseTransformDirection(velocity);
            AngleOfAttack = Mathf.Atan2(-localVelocity.y, localVelocity.z) * Mathf.Rad2Deg;
            float alpha = Mathf.DeltaAngle(0f, AngleOfAttack + incidence - zeroLiftAngle
                + Mathf.Clamp(Deflection, -1f, 1f) * controlAuthority);
            float excessAngle = Mathf.Max(0f, Mathf.Abs(alpha) - stallAngle);
            StallDepth = Mathf.Clamp01(excessAngle / 30f);

            float attachedLift = liftSlope * Mathf.Clamp(alpha, -stallAngle, stallAngle) * Mathf.Deg2Rad;
            float liftCoefficient = attachedLift * Mathf.Exp(-excessAngle / 18f);
            liftCoefficient *= 1f - Mathf.InverseLerp(55f, 90f, Mathf.Abs(alpha));
            float dragCoefficient = baseDrag + inducedDrag * attachedLift * attachedLift
                + stallDrag * StallDepth;

            Vector3 velocityDirection = velocity / Mathf.Sqrt(speedSquared);
            Vector3 spanCrossVelocity = Vector3.Cross(velocityDirection, transform.right);
            // The cross product stays perpendicular to the flow. The spanwise
            // component of the velocity does not produce lift.
            float chordPlaneFraction = spanCrossVelocity.sqrMagnitude;
            float pressureTimesArea = 0.5f * AirDensity * speedSquared * area;
            Vector3 lift = spanCrossVelocity.normalized
                * (pressureTimesArea * liftCoefficient * chordPlaneFraction);
            Vector3 drag = -velocityDirection * (pressureTimesArea * dragCoefficient);

            body.AddForceAtPosition(lift + drag, position, ForceMode.Force);
        }
    }
}
