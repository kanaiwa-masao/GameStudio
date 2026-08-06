using UnityEngine;
using UnityEngine.SceneManagement;

public class ClearSceneController : MonoBehaviour
{
    [Header("Behavior")]
    [SerializeField] private float _duration = 3f;

    [Header("Fallback (used only if no GameManager)")]
    [SerializeField] private string _fallbackTitleSceneName = "Title";

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Invoke(nameof(GoToTitle), _duration);
    }

    void GoToTitle()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.LoadTitle();
        else
            SceneManager.LoadScene(_fallbackTitleSceneName);
    }
}
