using System;
using UnityEngine;

public class PlayerController : MonoBehaviour, IDamageable
{
    [SerializeField] private CharacterController _body;
    [SerializeField] private int _hp;

    private float _liveTime;

    public event Action<int> OnDamage;
    public Vector3 BodyPosition => _body.bounds.center;

    // ------------------------------
    private void Start() => RefreshUI();
    private void Update() => UpdateLiveTime();
    // ------------------------------

    public void Damage(int damage)
    {
        _hp -= damage;

        if (0 < _hp)
        {
            OnDamage?.Invoke(_hp);
        }
        else
        {
            GameManager.Instance.GameOver();
        }
    }

    private void UpdateLiveTime()
    {
        if (!GameManager.Instance.IsPlaying) return;

        _liveTime += Time.deltaTime;

        if (1 <= _liveTime)
        {
            ScoreManager.Instance.AddSurvivalScore(1);
            _liveTime--;
        }
    }

    private void RefreshUI()
    {
        OnDamage?.Invoke(_hp);
    }
}
