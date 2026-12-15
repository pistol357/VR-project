using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultUIController : MonoBehaviour
{
    private const string GAME_SCENE = "GameScene";

    [SerializeField] private TextMeshProUGUI _survivalScoreUI;
    [SerializeField] private TextMeshProUGUI _killScoreUI;
    [SerializeField] private TextMeshProUGUI _totalScoreUI;
    [SerializeField] private Button _retryButton;
    [SerializeField] private Button _exitButton;

    // ------------------------------
    private void OnEnable() => BindEvents();
    private void Start() => RefreshUI();
    private void OnDisable() => UnbindEvents();
    // ------------------------------

    private void LoadGameScene()
    {
        SceneManager.LoadScene(GAME_SCENE);
        ScoreManager.Instance.ResetScore();
    }

    private void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void BindEvents()
    {
        _retryButton.onClick.AddListener(LoadGameScene);
        _exitButton.onClick.AddListener(ExitGame);
    }

    private void UnbindEvents()
    {
        _retryButton.onClick.RemoveListener(LoadGameScene);
        _exitButton.onClick.RemoveListener(ExitGame);
    }

    private void RefreshUI()
    {
        if (ScoreManager.Instance == null)
        {
            _survivalScoreUI.text = $"Survival Score : {0}";
            _killScoreUI.text = $"Kill Score : {0}";
            _totalScoreUI.text = $"Total Score : {0}";
            
            return;
        }

        _survivalScoreUI.text = $"Survival Score : {ScoreManager.Instance.SurvivalScore}";
        _killScoreUI.text = $"Kill Score : {ScoreManager.Instance.KillScore}";
        _totalScoreUI.text = $"Total Score : {ScoreManager.Instance.TotalScore}";
    }
}
