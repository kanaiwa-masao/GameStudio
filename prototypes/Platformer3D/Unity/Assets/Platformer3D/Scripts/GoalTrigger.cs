using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public class GoalTrigger : MonoBehaviour
{
    [SerializeField] private string _playerTag = "Player";

    [Header("Fallback (used only if no GameManager)")]
    [SerializeField] private string _nextSceneName = "Stage2";

    private bool _triggered;

    void Reset()
    {
        // Ensure collider is a trigger when added in editor
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (_triggered) return;
        if (!other.CompareTag(_playerTag)) return;
        _triggered = true;

        // Stop the timer if present in the scene
        var timer = FindFirstObjectByType<TimerUI>();
        if (timer != null) timer.Stop();

        if (GameManager.Instance != null)
            GameManager.Instance.AdvanceFromCurrentStage();
        else
            SceneManager.LoadScene(_nextSceneName);
    }
}
