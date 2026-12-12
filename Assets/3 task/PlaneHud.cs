using UnityEngine;

namespace SimulationCourse
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PlaneHud : MonoBehaviour
    {
        [SerializeField] private PlaneController controller;
        [SerializeField] private PlaneEngine engine;
        [SerializeField] private AeroSurface leftWing;
        [SerializeField] private AeroSurface rightWing;

        private Rigidbody body;
        private Vector3 previousVelocity;
        private GUIStyle panel;

        public float GForce { get; private set; } = 1f;
        public bool IsStalled => (leftWing != null && leftWing.StallDepth > 0f)
            || (rightWing != null && rightWing.StallDepth > 0f);

        private void Awake() => body = GetComponent<Rigidbody>();

        private void OnEnable() => previousVelocity = body.velocity;

        private void FixedUpdate()
        {
            Vector3 acceleration = (body.velocity - previousVelocity) / Time.fixedDeltaTime;
            previousVelocity = body.velocity;
            Vector3 up = body.rotation * Vector3.up;
            GForce = Vector3.Dot(acceleration - Physics.gravity, up)
                / Mathf.Max(0.01f, Physics.gravity.magnitude);
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint)
                return;

            Vector3 velocity = body.velocity;
            float speed = velocity.magnitude;
            Vector3 localVelocity = Quaternion.Inverse(body.rotation) * velocity;
            float alpha = speed < 0.1f ? 0f : Mathf.Atan2(-localVelocity.y, localVelocity.z) * Mathf.Rad2Deg;
            Vector3 forward = transform.forward;
            float pitch = Mathf.Asin(Mathf.Clamp(forward.y, -1f, 1f)) * Mathf.Rad2Deg;
            float roll = Mathf.Atan2(-transform.right.y, transform.up.y) * Mathf.Rad2Deg;
            float heading = Mathf.Repeat(Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg, 360f);
            float thrust = engine == null ? 0f : engine.Thrust / 1000f;
            float throttle = controller == null ? 0f : controller.ThrottleLevel * 100f;
            string stall = IsStalled ? "\n<b><color=#FF8468>СВАЛИВАНИЕ</color></b>" : "";
            string inputHint = "";
            if (controller != null && !controller.HasKeyboard)
                inputHint = "\n<b><color=#FFCF86>Клавиатура недоступна. Перезапустите Unity.</color></b>";
            else if (speed < 1f && throttle < 1f)
                inputHint = "\nУдерживайте Shift, чтобы прибавить газ.";

            string telemetry =
                $"Скорость   {speed:0.0} м/с  ·  {speed * 3.6f:0} км/ч\n" +
                $"Угол атаки   {alpha:0.0}°  ·  Высота   {body.position.y:0} м\n" +
                $"Тяга   {thrust:0.00} кН  ·  Газ   {throttle:0}%\n" +
                $"Вертикальная скорость   {velocity.y:+0.0;-0.0;0.0} м/с\n" +
                $"Крен   {roll:0}°  ·  Тангаж   {pitch:0}°  ·  Курс   {heading:000}°\n" +
                $"Перегрузка   {GForce:0.00} g{stall}{inputHint}";

            if (panel == null)
            {
                panel = new GUIStyle(GUI.skin.box)
                {
                    alignment = TextAnchor.UpperLeft,
                    richText = true,
                    padding = new RectOffset(14, 14, 10, 10),
                    normal = { textColor = Color.white }
                };
            }

            panel.fontSize = Mathf.Clamp(Screen.height / 45, 13, 24);
            var content = new GUIContent(telemetry);
            float width = Mathf.Min(Screen.width - 24f, panel.CalcSize(content).x + 6f);
            panel.wordWrap = true;
            GUI.Box(new Rect(12f, 12f, width, panel.CalcHeight(content, width)), content, panel);
        }
    }
}
