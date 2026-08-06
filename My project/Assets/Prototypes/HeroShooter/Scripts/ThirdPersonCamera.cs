// PROTOTYPE - NOT FOR PRODUCTION
// Question: Can a Unity 6.3 LTS third-person shooter prototype cover move/aim/shoot/destroy in 3-5 days?
// Date: 2026-05-10

using UnityEngine;

namespace HeroShooterPrototype
{
    /// <summary>
    /// Diagonal-rear follow camera. Smoothly trails the target with a fixed offset
    /// and looks at a slightly-raised aim point on the target.
    /// Attach to the Main Camera in the scene; assign Target = the player root.
    /// </summary>
    public class ThirdPersonCamera : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform _target;

        [Header("Offset (in world space)")]
        [Tooltip("Default = above-right-behind. Tweak in inspector to taste.")]
        [SerializeField] private Vector3 _offset = new Vector3(2.5f, 4.5f, -5.5f);

        [Header("Tuning")]
        [SerializeField] private float _followLerp = 8f;
        [SerializeField] private float _lookHeightOffset = 1.2f;

        private void LateUpdate()
        {
            if (_target == null) return;

            Vector3 desired = _target.position + _offset;
            transform.position = Vector3.Lerp(transform.position, desired, _followLerp * Time.deltaTime);
            transform.LookAt(_target.position + Vector3.up * _lookHeightOffset);
        }
    }
}
