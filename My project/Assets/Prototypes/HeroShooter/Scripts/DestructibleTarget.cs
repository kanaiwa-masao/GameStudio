// PROTOTYPE - NOT FOR PRODUCTION
// Question: Can a Unity 6.3 LTS third-person shooter prototype cover move/aim/shoot/destroy in 3-5 days?
// Date: 2026-05-10

using UnityEngine;

namespace HeroShooterPrototype
{
    /// <summary>
    /// A breakable target. Takes damage from EnergyBullet hits and self-destructs
    /// when HP drops to zero, spawning optional VFX and SFX at its position.
    /// Attach to any object with a Collider. Bullets call Hit() via OnCollisionEnter.
    /// </summary>
    public class DestructibleTarget : MonoBehaviour
    {
        [SerializeField] private int _hitPoints = 1;
        [SerializeField] private GameObject _destroyVfxPrefab;
        [SerializeField] private AudioClip _destroySfx;

        public void Hit(int damage, Vector3 hitPoint)
        {
            _hitPoints -= damage;
            if (_hitPoints <= 0)
            {
                if (_destroyVfxPrefab != null) Instantiate(_destroyVfxPrefab, transform.position, Quaternion.identity);
                if (_destroySfx != null) AudioSource.PlayClipAtPoint(_destroySfx, transform.position);
                Destroy(gameObject);
            }
        }
    }
}
