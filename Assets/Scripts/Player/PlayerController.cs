using System;
using UnityEngine;

public class PlayerController : MonoBehaviour, IDamageable
{
    [SerializeField] private CharacterController _body;
    [SerializeField] private int _hp;

    public event Action<int> OnDamage;
    public Vector3 BodyPosition => _body.bounds.center;

    public void Damage(int damage)
    {
        _hp -= damage;

        OnDamage?.Invoke(_hp);
    }
}
