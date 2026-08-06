using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Scenes")]
    [SerializeField] private string[] _stageSceneNames = { "Stage1", "Stage2", "Stage3" };
    [SerializeField] private string _titleSceneName = "Title";
    [SerializeField] private string _clearSceneName = "Clear";

    [Header("Stage Time Limits (seconds)")]
    [SerializeField] private float[] _stageTimeLimits = { 60f, 90f, 120f };

    public int CurrentStageIndex { get; private set; }
    public float CurrentStageTimeLimit { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SyncWithActiveScene();
    }

    // Auto-detect which stage we're in when entering a scene directly via Play.
    void SyncWithActiveScene()
    {
        string active = SceneManager.GetActiveScene().name;
        for (int i = 0; i < _stageSceneNames.Length; i++)
        {
            if (_stageSceneNames[i] == active)
            {
                CurrentStageIndex = i;
                CurrentStageTimeLimit = i < _stageTimeLimits.Length ? _stageTimeLimits[i] : 60f;
                return;
            }
        }
    }

    public void StartStage(int index)
    {
        if (index < 0 || index >= _stageSceneNames.Length) return;
        CurrentStageIndex = index;
        CurrentStageTimeLimit = index < _stageTimeLimits.Length ? _stageTimeLimits[index] : 60f;
        SceneManager.LoadScene(_stageSceneNames[index]);
    }

    public void AdvanceFromCurrentStage()
    {
        int next = CurrentStageIndex + 1;
        if (next >= _stageSceneNames.Length)
            LoadClear();
        else
            StartStage(next);
    }

    public void RestartFromStage1() => StartStage(0);
    public void LoadTitle() { CurrentStageIndex = 0; SceneManager.LoadScene(_titleSceneName); }
    public void LoadClear() => SceneManager.LoadScene(_clearSceneName);
}
