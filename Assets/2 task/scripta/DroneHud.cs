using UnityEngine;

namespace SimulationCourse
{
    public sealed class DroneHud : MonoBehaviour
    {
        [SerializeField] private GateCourse _course;
        [SerializeField] private DroneAutoLevel _autoLevel;

        private GUIStyle _style;

        private void OnGUI()
        {
            if (_course == null) return;

            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 22,
                    normal = { textColor = Color.white }
                };
            }

            string status = _course.Finished
                ? $"ГОТОВО! Время: {_course.Elapsed:F2} с"
                : $"Рамки: {_course.Passed} / {_course.Total}   Время: {_course.Elapsed:F2} с";

            string level = _autoLevel != null
                ? $"Стабилизатор: {(_autoLevel.Enabled ? "ВКЛ" : "ВЫКЛ")}  (L — переключить)"
                : string.Empty;

            GUI.Box(new Rect(10, 10, 420, 80), GUIContent.none);
            GUI.Label(new Rect(20, 15, 400, 30), status, _style);
            if (!string.IsNullOrEmpty(level))
                GUI.Label(new Rect(20, 50, 400, 30), level, _style);
        }
    }
}