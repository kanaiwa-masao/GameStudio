using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleSceneController : MonoBehaviour
{
    [Header("Fallback (used only if no GameManager)")]
    [SerializeField] private string _fallbackStage1SceneName = "Stage1";

    void Start()
    {
        // Title needs the cursor visible for button interaction.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Wire this to the Start button's OnClick() in the Inspector.
    public void OnStartClicked()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.StartStage(0);
        else
            SceneManager.LoadScene(_fallbackStage1SceneName);
    }
}
