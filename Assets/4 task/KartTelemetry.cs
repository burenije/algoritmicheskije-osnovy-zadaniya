using UnityEngine;

namespace SimulationCourse
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(KartController))]
    public sealed class KartTelemetry : MonoBehaviour
    {
        private KartController _kart;
        private GUIStyle _style;

        private void Awake() => _kart = GetComponent<KartController>();

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || _kart.Engine == null)
                return;

            WheelState[] wheels = _kart.Wheels;
            float rearFx = wheels[KartController.RearLeft].Fx + wheels[KartController.RearRight].Fx;
            float frontFy = wheels[KartController.FrontLeft].Fy + wheels[KartController.FrontRight].Fy;
            float speed = _kart.Speed;
            KartEngine engine = _kart.Engine;
            string rpm = engine.LimiterActive
                ? $"<color=#FFAF73>{engine.CurrentRpm:0}</color>"
                : $"{engine.CurrentRpm:0}";
            string handbrake = _kart.HandbrakeActive ? "<b><color=#FFAF73>ВКЛ</color></b>" : "выкл";

            string telemetry =
                $"<b>КАРТИНГ</b>   {speed:0.0} м/с  ·  {speed * 3.6f:0} км/ч\n" +
                $"Обороты   {rpm} / {engine.MaxRpm:0} об/мин\n" +
                $"Момент двигателя   {engine.CombustionTorque:0.0} Н·м\n" +
                $"Задняя ось Fx   {rearFx:+0;-0;0} Н   ·   Передняя ось Fy   {frontFy:+0;-0;0} Н\n" +
                $"vlat, м/с   ПЛ {wheels[0].VLat:+0.0;-0.0;0.0}   ПП {wheels[1].VLat:+0.0;-0.0;0.0}\n" +
                $"                   ЗЛ {wheels[2].VLat:+0.0;-0.0;0.0}   ЗП {wheels[3].VLat:+0.0;-0.0;0.0}\n" +
                $"Ручник   {handbrake}\n\n" +
                "W газ   S тормоз   A/D руль   Space ручник";

            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.box)
                {
                    alignment = TextAnchor.UpperLeft,
                    padding = new RectOffset(14, 14, 11, 11),
                    richText = true,
                    normal = { textColor = Color.white }
                };
            }

            _style.fontSize = Mathf.Clamp(Screen.height / 40, 13, 24);
            var content = new GUIContent(telemetry);
            float width = Mathf.Min(Screen.width - 24f, _style.CalcSize(content).x + 8f);
            _style.wordWrap = true;
            GUI.Box(new Rect(12f, 12f, width, _style.CalcHeight(content, width)), content, _style);
        }
    }
}
