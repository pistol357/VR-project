using UnityEngine;

public class EnemyController : MonoBehaviour, IDamageable
{
    [SerializeField] private int _hp;

    public void Damage(int damage)
    {
        _hp -= damage;

        if(_hp <= 0)
        {
            Destroy(gameObject);
        }
    }
}
