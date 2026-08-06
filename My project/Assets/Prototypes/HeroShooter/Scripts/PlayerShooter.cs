// PROTOTYPE - NOT FOR PRODUCTION
// Question: Can a Unity 6.3 LTS third-person shooter prototype cover move/aim/shoot/destroy in 3-5 days?
// Date: 2026-05-10

using UnityEngine;
using UnityEngine.InputSystem;

namespace HeroShooterPrototype
{
    /// <summary>
    /// Mouse-aimed energy bullet shooter. Projects the mouse cursor onto a horizontal
    /// plane at chest height, rotates the player toward that point, and on Fire input
    /// spawns a bullet from the muzzle in that direction.
    /// </summary>
    public class PlayerShooter : MonoBehaviour
    {
        [Header("Bullet")]
        [SerializeField] private GameObject _bulletPrefab;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private float _bulletSpeed = 25f;
        [SerializeField] private float _fireCooldown = 0.15f;

        [Header("Aim")]
        [SerializeField] private float _aimPlaneHeight = 1f;
        [SerializeField] private float _bodyTurnLerp = 12f;

        private Camera _mainCamera;
        private float _nextFireTime;

        private void Awake()
        {
            _mainCamera = Camera.main;
        }

        private void Update()
        {
            Vector3 aimPoint = GetAimPoint();
            Vector3 toAim = aimPoint - transform.position;
            toAim.y = 0f;

            if (toAim.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(toAim);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, _bodyTurnLerp * Time.deltaTime);
            }
        }

        // Called by PlayerInput component (Behavior: "Send Messages") for action "Fire".
        public void OnFire(InputValue value)
        {
            if (!value.isPressed) return;
            if (Time.time < _nextFireTime) return;
            _nextFireTime = Time.time + _fireCooldown;

            Vector3 aimPoint = GetAimPoint();
            Vector3 dir = aimPoint - _muzzle.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.001f) return;
            dir.Normalize();

            GameObject bullet = Instantiate(_bulletPrefab, _muzzle.position, Quaternion.LookRotation(dir));
            if (bullet.TryGetComponent<EnergyBullet>(out var energy))
            {
                energy.Launch(dir, _bulletSpeed);
            }
        }

        private Vector3 GetAimPoint()
        {
            if (_mainCamera == null || Mouse.current == null)
            {
                return transform.position + transform.forward * 5f;
            }

            Vector2 screenPos = Mouse.current.position.ReadValue();
            Ray ray = _mainCamera.ScreenPointToRay(screenPos);
            Plane plane = new Plane(Vector3.up, new Vector3(0f, transform.position.y + _aimPlaneHeight, 0f));
            if (plane.Raycast(ray, out float distance))
            {
                return ray.GetPoint(distance);
            }
            return transform.position + transform.forward * 5f;
        }
    }
}
