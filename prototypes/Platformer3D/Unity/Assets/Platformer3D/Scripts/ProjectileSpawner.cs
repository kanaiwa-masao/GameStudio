using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    [Header("Projectile")]
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private float _speed = 12f;
    [SerializeField] private float _lifetime = 5f;
    [SerializeField] private float _knockbackForce = 8f;

    [Header("Spawn Timing")]
    [SerializeField] private float _spawnInterval = 1.5f;
    [SerializeField] private float _spawnIntervalRandom = 0.5f;
    [SerializeField] private float _startDelay = 1.5f;

    [Header("Spawn Geometry")]
    [Tooltip("通常は Player を割り当てる。常に Target の左右どちらかから弾が飛んでくる。")]
    [SerializeField] private Transform _target;
    [Tooltip("Target の X 軸から ±この距離だけ離れた位置に出現（カメラ外を狙う値）")]
    [SerializeField] private float _sideDistance = 15f;
    [Tooltip("出現 Y のランダム範囲(対称)")]
    [SerializeField] private float _spawnYRange = 1.5f;
    [Tooltip("出現 Y の基本オフセット (Target からの高さ)")]
    [SerializeField] private float _spawnYOffset = 1f;
    [Tooltip("出現 Z のランダム範囲(対称)")]
    [SerializeField] private float _spawnZRange = 4f;

    private float _nextSpawnTime;

    void Start()
    {
        _nextSpawnTime = Time.time + _startDelay;
    }

    void Update()
    {
        if (_target == null || _projectilePrefab == null) return;
        if (Time.time < _nextSpawnTime) return;

        Spawn();
        _nextSpawnTime = Time.time + GetInterval();
    }

    float GetInterval()
    {
        float r = Random.Range(-_spawnIntervalRandom, _spawnIntervalRandom);
        return Mathf.Max(0.1f, _spawnInterval + r);
    }

    void Spawn()
    {
        bool fromLeft = Random.value < 0.5f;

        Vector3 spawnPos = _target.position;
        spawnPos.x += fromLeft ? -_sideDistance : _sideDistance;
        spawnPos.y += _spawnYOffset + Random.Range(-_spawnYRange, _spawnYRange);
        spawnPos.z += Random.Range(-_spawnZRange, _spawnZRange);

        Vector3 direction = fromLeft ? Vector3.right : Vector3.left;

        GameObject proj = Instantiate(_projectilePrefab, spawnPos, Quaternion.LookRotation(direction));
        Projectile p = proj.GetComponent<Projectile>();
        if (p != null) p.Initialize(direction, _speed, _lifetime, _knockbackForce);
    }
}
