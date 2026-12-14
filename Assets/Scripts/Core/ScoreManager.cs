using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private int _survivalScore;
    [SerializeField] private int _killScore;
    [SerializeField] private int _totalScore;

    public static ScoreManager Instance { get; private set; }
    public event Action<int> OnScoreChange;
    public int SurvivalScore => _survivalScore;
    public int KillScore => _killScore;
    public int TotalScore => _totalScore;

    // ------------------------------
    private void Awake() => SetSingleton();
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
        OnScoreChange?.Invoke(_totalScore);
    }

    public void ResetScore()
    {
        _survivalScore = _killScore = _totalScore = 0;
        OnScoreChange?.Invoke(_totalScore);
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
