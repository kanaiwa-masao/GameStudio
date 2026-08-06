using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform _target;
    [SerializeField] private Vector3 _targetOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Distance")]
    [SerializeField] private float _distance = 5f;

    [Header("Rotation")]
    [SerializeField] private float _mouseSensitivity = 0.15f;
    [SerializeField] private float _minPitch = -20f;
    [SerializeField] private float _maxPitch = 60f;
    [SerializeField] private bool _invertY = false;

    [Header("Cursor")]
    [SerializeField] private bool _lockCursorOnStart = true;

    private float _yaw;
    private float _pitch = 15f;

    void Start()
    {
        if (_lockCursorOnStart)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        if (_target != null) _yaw = _target.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (_target == null) return;

        if (Mouse.current != null)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            _yaw += delta.x * _mouseSensitivity;
            float dy = delta.y * _mouseSensitivity * (_invertY ? 1f : -1f);
            _pitch = Mathf.Clamp(_pitch + dy, _minPitch, _maxPitch);
        }

        Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
        Vector3 pivot = _target.position + _targetOffset;
        transform.position = pivot + rot * new Vector3(0f, 0f, -_distance);
        transform.LookAt(pivot);
    }
}
