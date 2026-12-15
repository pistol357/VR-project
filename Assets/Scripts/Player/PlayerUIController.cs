using TMPro;
using UnityEngine;

public class PlayerUIController : MonoBehaviour
{
    [SerializeField] private PlayerController _player;
    [SerializeField] private TextMeshProUGUI _hpUI;
    [SerializeField] private TextMeshProUGUI _scoreUI;

    // ------------------------------
    private void OnEnable() => BindEvents();
    private void Start() => OnStart();
    private void OnDisable() => UnbindEvents();
    // ------------------------------

    private void RefreshHpUI(int hp)
    {
        string text = "";
        for (int i = 0; i < hp; i++)
        {
            text += "♥";
        }

        _hpUI.text = text;
    }

    private void RefreshScoreUI(int score)
    {
        _scoreUI.text = $"Score : {score}";
    }

    private void OnStart()
    {
        ScoreManager.Instance.ResetScore();
    }

    private void BindEvents()
    {
        _player.OnDamage += RefreshHpUI;
        ScoreManager.Instance.OnScoreChanged += RefreshScoreUI;
    }

    private void UnbindEvents()
    {
        _player.OnDamage -= RefreshHpUI;

        if (ScoreManager.Instance == null) return;

        ScoreManager.Instance.OnScoreChanged -= RefreshScoreUI;
    }
}
