using System.Collections.Generic;
using UnityEngine;

namespace SimulationCourse
{
    public class TargetSpawner : MonoBehaviour
    {
        [Header("Ссылки")]
        [SerializeField] private GameObject _targetPrefab;
        [SerializeField] private Transform _cannon;

        [Header("Настройки спавна")]
        [SerializeField] private float _spawnInterval = 2f;
        [SerializeField, Min(1)] private int _maxAlive = 4;
        [SerializeField] private float _distanceAhead = 40f;
        [SerializeField] private float _height = 8f;
        [SerializeField] private float _spread = 10f;

        [Header("Параметры мишени (случайные)")]
        [SerializeField] private Vector2 _massRange = new Vector2(1f, 5f);
        [SerializeField] private Vector2 _radiusRange = new Vector2(0.4f, 1f);
        [SerializeField] private Vector2 _speedRange = new Vector2(2f, 5f);
        [SerializeField] private float _lifetime = 15f;

        private readonly List<GameObject> _alive = new List<GameObject>();
        private float _timer;

        private void Update()
        {
            for (int i = _alive.Count - 1; i >= 0; i--)
                if (_alive[i] == null) _alive.RemoveAt(i);

            _timer += Time.deltaTime;
            if (_timer >= _spawnInterval && _alive.Count < _maxAlive)
            {
                _timer = 0f;
                Spawn();
            }
        }

        private void Spawn()
        {
            Vector3 basePos = _cannon.position + _cannon.forward * _distanceAhead;
            Vector3 pos = basePos
                + Vector3.up * _height
                + _cannon.right * Random.Range(-_spread, _spread);

            GameObject go = Instantiate(_targetPrefab, pos, Quaternion.identity);
            var target = go.GetComponent<Target>();

            float m = Random.Range(_massRange.x, _massRange.y);
            float r = Random.Range(_radiusRange.x, _radiusRange.y);

            float speed = Random.Range(_speedRange.x, _speedRange.y);
            Vector3 dir = (_cannon.right * Random.Range(-1f, 1f) + _cannon.forward * Random.Range(-0.3f, 0.3f)).normalized;
            Vector3 vel = dir * speed;

            target.Init(m, r, vel, _lifetime);
            _alive.Add(go);
        }
    }
}