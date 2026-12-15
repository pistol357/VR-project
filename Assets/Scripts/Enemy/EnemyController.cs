using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour, IDamageable, IPoolable
{
    private const float BONUS_DISTANCE = 1.5f;

    [SerializeField] private PlayerController _player;
    [SerializeField] private NavMeshAgent _navMeshAgent;
    [SerializeField] private BoxCollider _collider;
    [SerializeField] private int _hp;
    [SerializeField] private int _dropScore;
    [SerializeField] private GameObject _ammoPrefab;

    public ObjectType Type
    {
        get
        {
            return ObjectType.Enemy;
        }
    }

    // ------------------------------
    private void OnEnable() => BindEvents();
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            Attack(player);
        }
    }
    private void Update() => Move();
    private void OnDisable() => UnbindEvents();
    // ------------------------------

    public void SetPlayer(PlayerController player)
    {
        _player = player;
    }

    private void Move()
    {
        _navMeshAgent.SetDestination(_player.BodyPosition);
    }

    private void Attack(IDamageable target)
    {
        target.Damage(1);

        Return();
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
        if (Vector3.Distance(_collider.bounds.center, _player.BodyPosition) < BONUS_DISTANCE)
        {
            count++;
        }

        for(int i = 0; i < count; i++)
        {
            ScoreManager.Instance.AddKillScore(_dropScore);
            GameObject ammo = Instantiate(_ammoPrefab, transform.position + new Vector3(0, 1, 0), Quaternion.identity);
        }

        Return();
    }

    private void Return()
    {
        Destroy(gameObject);
    }

    private void BindEvents()
    {
        GameManager.Instance.OnGameOver += Return;
    }

    private void UnbindEvents()
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.OnGameOver -= Return;
    }
}
