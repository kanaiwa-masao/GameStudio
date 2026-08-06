// PROTOTYPE - NOT FOR PRODUCTION
// Question: Can a Unity 6.3 LTS third-person shooter prototype cover move/aim/shoot/destroy in 3-5 days?
// Date: 2026-05-10

using UnityEngine;
using UnityEngine.InputSystem;

namespace HeroShooterPrototype
{
    /// <summary>
    /// Camera-relative WASD movement using CharacterController + new Input System.
    /// Hook the Move action of your PlayerInput component to send messages or invoke OnMove.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 6f;
        [SerializeField] private float _gravity = -20f;

        [Header("References")]
        [Tooltip("Camera the input is interpreted relative to. Auto-fills with Camera.main if empty.")]
        [SerializeField] private Transform _cameraTransform;

        private CharacterController _controller;
        private Vector2 _moveInput;
        private float _verticalVelocity;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (_cameraTransform == null && Camera.main != null)
            {
                _cameraTransform = Camera.main.transform;
            }
        }

        // Called by PlayerInput component (Behavior: "Send Messages") for action "Move".
        public void OnMove(InputValue value)
        {
            _moveInput = value.Get<Vector2>();
        }

        private void Update()
        {
            if (_cameraTransform == null) return;

            Vector3 camForward = _cameraTransform.forward;
            Vector3 camRight = _cameraTransform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 horizontal = (camForward * _moveInput.y + camRight * _moveInput.x) * _moveSpeed;

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            _verticalVelocity += _gravity * Time.deltaTime;

            Vector3 velocity = horizontal + Vector3.up * _verticalVelocity;
            _controller.Move(velocity * Time.deltaTime);
        }
    }
}
