using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private string _playerTag = "Player";

    private Vector3 _direction;
    private float _speed;
    private float _knockbackForce;
    private bool _consumed;

    public void Initialize(Vector3 direction, float speed, float lifetime, float knockbackForce)
    {
        _direction = direction.normalized;
        _speed = speed;
        _knockbackForce = knockbackForce;
        Destroy(gameObject, lifetime);
    }

    void Reset()
    {
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void Update()
    {
        transform.position += _direction * _speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (_consumed) return;
        if (!other.CompareTag(_playerTag)) return;
        _consumed = true;

        PlayerController pc = other.GetComponent<PlayerController>();
        if (pc == null) pc = other.GetComponentInParent<PlayerController>();
        if (pc != null) pc.ApplyKnockback(_direction, _knockbackForce);

        Destroy(gameObject);
    }
}
