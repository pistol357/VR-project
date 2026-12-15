using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private int _survivalScore;
    [SerializeField] private int _killScore;
    [SerializeField] private int _totalScore;

    private static ScoreManager _instance;

    public static ScoreManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<ScoreManager>();
            }

            return _instance;
        }
    }
    public event Action<int> OnScoreChanged;
    public int SurvivalScore => _survivalScore;
    public int KillScore => _killScore;
    public int TotalScore => _totalScore;

    // ------------------------------
    private void Awake() => SetSingleton();
    private void Start() => ResetScore();
    // ------------------------------

    public void AddSurvivalScore(int score)
    {
        _survivalScore += score;
        AddScore(score);
    }

    public void AddKillScore(int score)
    {
        _killScore += score;
        AddScore(score);
    }

    private void AddScore(int score)
    {
        _totalScore += score;
        OnScoreChanged?.Invoke(_totalScore);
    }

    public void ResetScore()
    {
        _survivalScore = _killScore = _totalScore = 0;
        OnScoreChanged?.Invoke(_totalScore);
    }

    private void SetSingleton()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
