using UnityEngine;

public class Spin : MonoBehaviour
{
    [SerializeField] private Vector3 axis = Vector3.up;   // ось вращения (локальная)
    [SerializeField] private float speed = 90f;            // градусов в секунду

    private void Update()
    {
        transform.Rotate(axis, speed * Time.deltaTime, Space.Self);
    }
}