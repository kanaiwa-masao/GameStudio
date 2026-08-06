using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _moveSpeed = 6f;
    [SerializeField, Range(0f, 1f)] private float _rotationLerp = 0.2f;

    [Header("Jump")]
    [SerializeField] private float _jumpHeight1 = 2.5f;
    [SerializeField] private float _jumpHeight2 = 1.5f;
    [SerializeField] private float _gravity = 25f;
    [SerializeField] private int _maxAirJumps = 1;

    [Header("Knockback")]
    [SerializeField] private float _knockbackDecayTime = 0.3f;

    [Header("Respawn")]
    [SerializeField] private float _respawnY = -10f;

    [Header("References")]
    [SerializeField] private Transform _cameraTransform;

    [Header("Audio (optional)")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _jumpClip;
    [SerializeField] private AudioClip _landClip;

    [Header("Animator (optional)")]
    [SerializeField] private Animator _animator;

    private CharacterController _cc;
    private Vector2 _moveInput;
    private bool _jumpQueued;
    private float _verticalVelocity;
    private int _airJumpsUsed;
    private Vector3 _externalVelocity;
    private bool _wasGrounded;
    private Vector3 _spawnPosition;

    void Awake()
    {
        _cc = GetComponent<CharacterController>();
        if (_cameraTransform == null && Camera.main != null)
            _cameraTransform = Camera.main.transform;
        _spawnPosition = transform.position;
    }

    // --- PlayerInput "Send Messages" callbacks ---
    public void OnMove(InputValue value) => _moveInput = value.Get<Vector2>();
    public void OnJump(InputValue value)
    {
        if (value.isPressed) _jumpQueued = true;
    }
    // --------------------------------------------

    void Update()
    {
        bool isGrounded = _cc.isGrounded;

        // Land detection
        if (isGrounded && !_wasGrounded)
        {
            _airJumpsUsed = 0;
            if (_landClip != null && _audioSource != null)
                _audioSource.PlayOneShot(_landClip);
        }

        // Camera-relative input direction
        Vector3 inputDir = Vector3.zero;
        if (_cameraTransform != null)
        {
            Vector3 camFwd = _cameraTransform.forward; camFwd.y = 0f; camFwd.Normalize();
            Vector3 camRight = _cameraTransform.right; camRight.y = 0f; camRight.Normalize();
            inputDir = camFwd * _moveInput.y + camRight * _moveInput.x;
            if (inputDir.sqrMagnitude > 1f) inputDir.Normalize();
        }
        Vector3 inputVel = inputDir * _moveSpeed;

        // Jump consumption
        if (_jumpQueued)
        {
            _jumpQueued = false;
            if (isGrounded)
            {
                _verticalVelocity = Mathf.Sqrt(2f * _gravity * _jumpHeight1);
                PlayJumpSfx();
            }
            else if (_airJumpsUsed < _maxAirJumps)
            {
                _verticalVelocity = Mathf.Sqrt(2f * _gravity * _jumpHeight2);
                _airJumpsUsed++;
                PlayJumpSfx();
            }
        }

        // Gravity
        if (isGrounded && _verticalVelocity < 0f)
            _verticalVelocity = -2f;
        else
            _verticalVelocity -= _gravity * Time.deltaTime;

        // External velocity decay (knockback push)
        float decay = Mathf.Max(_knockbackDecayTime, 0.0001f);
        _externalVelocity = Vector3.Lerp(_externalVelocity, Vector3.zero, Time.deltaTime / decay);

        // Final motion
        Vector3 finalVel = inputVel + _externalVelocity;
        finalVel.y = _verticalVelocity;
        Vector3 motion = finalVel * Time.deltaTime;

        // Ride moving platforms while grounded
        if (isGrounded)
        {
            Vector3 origin = transform.position + Vector3.up * 0.1f;
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 0.5f, ~0, QueryTriggerInteraction.Ignore))
            {
                MovingPlatform mp = hit.collider.GetComponent<MovingPlatform>();
                if (mp != null) motion += mp.DeltaPosition;
            }
        }

        _cc.Move(motion);

        // Face movement
        Vector3 flat = new Vector3(finalVel.x, 0f, finalVel.z);
        if (flat.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(flat);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, _rotationLerp);
        }

        // Animator hooks (optional)
        if (_animator != null)
        {
            float horizSpeed = new Vector2(finalVel.x, finalVel.z).magnitude;
            _animator.SetFloat("Speed", horizSpeed);
            _animator.SetBool("Grounded", isGrounded);
        }

        // Respawn if falling below threshold
        if (transform.position.y < _respawnY) Respawn();

        _wasGrounded = isGrounded;
    }

    void PlayJumpSfx()
    {
        if (_jumpClip != null && _audioSource != null)
            _audioSource.PlayOneShot(_jumpClip);
    }

    public void ApplyKnockback(Vector3 direction, float force)
    {
        direction.y = 0f;
        _externalVelocity += direction.normalized * force;
    }

    public void Respawn()
    {
        _cc.enabled = false;
        transform.position = _spawnPosition;
        _verticalVelocity = 0f;
        _externalVelocity = Vector3.zero;
        _cc.enabled = true;
    }

    public void SetSpawnPosition(Vector3 pos) => _spawnPosition = pos;
}
