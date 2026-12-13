using System;
using UnityEngine;

public class PlayerController : MonoBehaviour, IDamageable
{
    [SerializeField] private int _hp;

    public event Action<int> OnDamage;

    public void Damage(int damage)
    {
        _hp -= damage;

        OnDamage?.Invoke(_hp);
    }
}
