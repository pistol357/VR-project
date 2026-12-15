using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private const string GAMEOVER_SCENE = "GameOverScene";

    [SerializeField] private bool _isPlaying;

    public static GameManager Instance { get; private set; }
    public event Action OnGameStart;
    public event Action OnGameOver;
    public bool IsPlaying => _isPlaying;

    // ------------------------------
    private void Awake() => SetSingleton();
    // ------------------------------

    public void StartGame()
    {
        _isPlaying = true;
        ScoreManager.Instance.ResetScore();
        OnGameStart?.Invoke();
    }

    public void GameOver()
    {
        _isPlaying = false;
        OnGameOver?.Invoke();
        SceneManager.LoadScene(GAMEOVER_SCENE);
    }

    private void SetSingleton()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
