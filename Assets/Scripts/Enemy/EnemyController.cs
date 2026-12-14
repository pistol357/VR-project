using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour, IDamageable
{
    private const float BONUS_DISTANCE = 1.5f;

    [SerializeField] private PlayerController _player;
    [SerializeField] private NavMeshAgent _navMeshAgent;
    [SerializeField] private int _hp;
    [SerializeField] private GameObject _ammoPrefab;

    // ------------------------------
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            Attack(player);
        }
    }
    private void Update() => Move();
    // ------------------------------

    private void Move()
    {
        _navMeshAgent.SetDestination(_player.BodyPosition);
    }

    private void Attack(IDamageable target)
    {
        target.Damage(1);

        Destroy(gameObject);
    }

    public void SetPlayer(PlayerController player)
    {
        _player = player;
    }

    public void Damage(int damage)
    {
        _hp -= damage;

        if(_hp <= 0)
        {
            Dead();
        }
    }

    private void Dead()
    {
        int count = 1;
        if (Vector3.Distance(transform.position, _player.BodyPosition) < BONUS_DISTANCE)
        {
            count++;
        }

        for(int i = 0; i < count; i++)
        {
            GameObject ammo = Instantiate(_ammoPrefab, transform.position + new Vector3(0, 1, 0), Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
