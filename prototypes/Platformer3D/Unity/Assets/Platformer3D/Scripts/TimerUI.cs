using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TimerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text _text;

    [Header("Fallback (used only if no GameManager)")]
    [SerializeField] private float _fallbackTimeLimit = 60f;

    [Header("Behavior")]
    [SerializeField] private string _timeoutSceneName = "Stage1";

    private float _remaining;
    private bool _running;
    private bool _stopped;

    void Start()
    {
        _remaining = (GameManager.Instance != null)
            ? GameManager.Instance.CurrentStageTimeLimit
            : _fallbackTimeLimit;
        _running = true;
        UpdateText();
    }

    void Update()
    {
        if (!_running || _stopped) return;

        _remaining -= Time.deltaTime;
        if (_remaining <= 0f)
        {
            _remaining = 0f;
            _running = false;
            UpdateText();
            OnTimeout();
            return;
        }
        UpdateText();
    }

    void UpdateText()
    {
        if (_text == null) return;
        int total = Mathf.CeilToInt(_remaining);
        int m = total / 60;
        int s = total % 60;
        _text.text = $"{m:00}:{s:00}";
    }

    void OnTimeout()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RestartFromStage1();
        else
            SceneManager.LoadScene(_timeoutSceneName);
    }

    // Called by GoalTrigger so timer doesn't time-out during scene transition.
    public void Stop() => _stopped = true;
}
