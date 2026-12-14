using System;
using UnityEngine;

public class StartEnemyController : MonoBehaviour, IDamageable
{
    [SerializeField] private GameObject _ammoPrefab;

    public event Action OnDamage;

    public void Damage(int damage)
    {
        GameManager.Instance.StartGame();
        GameObject ammo = Instantiate(_ammoPrefab, transform.position + new Vector3(0, 1, 0), Quaternion.identity);
        Destroy(gameObject);
    }
}
