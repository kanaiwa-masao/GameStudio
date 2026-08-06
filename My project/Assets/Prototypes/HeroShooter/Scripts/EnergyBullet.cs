// PROTOTYPE - NOT FOR PRODUCTION
// Question: Can a Unity 6.3 LTS third-person shooter prototype cover move/aim/shoot/destroy in 3-5 days?
// Date: 2026-05-10

using UnityEngine;

namespace HeroShooterPrototype
{
    /// <summary>
    /// Energy projectile. Travels at constant speed via Rigidbody.linearVelocity.
    /// On collision: spawns impact VFX/SFX, deals damage to DestructibleTarget (if any), self-destructs.
    /// Auto-despawns after _lifeSeconds.
    ///
    /// Setup tips:
    /// - Rigidbody: useGravity = false, interpolation = Interpolate, collisionDetection = Continuous.
    /// - Collider must be NON-trigger (we use OnCollisionEnter).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class EnergyBullet : MonoBehaviour
    {
        [SerializeField] private float _lifeSeconds = 3f;
        [SerializeField] private int _damage = 1;
        [SerializeField] private GameObject _impactVfxPrefab;
        [SerializeField] private AudioClip _impactSfx;

        private Rigidbody _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.useGravity = false;
            Destroy(gameObject, _lifeSeconds);
        }

        public void Launch(Vector3 direction, float speed)
        {
            // Unity 6: linearVelocity replaces deprecated velocity property.
            _rb.linearVelocity = direction.normalized * speed;
        }

        private void OnCollisionEnter(Collision collision)
        {
            Vector3 hitPoint = collision.contactCount > 0 ? collision.GetContact(0).point : transform.position;

            if (collision.collider.TryGetComponent<DestructibleTarget>(out var target))
            {
                target.Hit(_damage, hitPoint);
            }

            if (_impactVfxPrefab != null) Instantiate(_impactVfxPrefab, hitPoint, Quaternion.identity);
            if (_impactSfx != null) AudioSource.PlayClipAtPoint(_impactSfx, hitPoint);

            Destroy(gameObject);
        }
    }
}
