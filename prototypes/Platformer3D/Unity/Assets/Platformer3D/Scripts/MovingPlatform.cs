using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Vector3 _offset = new Vector3(5f, 0f, 0f);
    [SerializeField] private float _duration = 2f;
    [SerializeField] private bool _pingPong = true;
    [SerializeField] private bool _useEaseInOut = true;

    private Vector3 _startPos;
    private float _time;
    private Vector3 _previousPos;

    // Per-frame delta exposed so the rider (Player) can keep up.
    public Vector3 DeltaPosition { get; private set; }

    void Start()
    {
        _startPos = transform.position;
        _previousPos = transform.position;
    }

    void Update()
    {
        _previousPos = transform.position;
        _time += Time.deltaTime;

        float raw = _time / Mathf.Max(_duration, 0.0001f);
        float t = _pingPong ? Mathf.PingPong(raw, 1f) : raw % 1f;
        if (_useEaseInOut) t = Mathf.SmoothStep(0f, 1f, t);

        transform.position = _startPos + _offset * t;
        DeltaPosition = transform.position - _previousPos;
    }
}
