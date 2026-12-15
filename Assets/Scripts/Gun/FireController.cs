using UnityEngine;

public class FireController : MonoBehaviour
{
    private const float FIRE_MAX_DISTANCE = 15f;
    private const float INSTANCE_KILL_DISTANCE = 3f;

    [SerializeField] private GunController _gunController;
    [SerializeField] private MagazineController _magazineController;
    [SerializeField] Transform _muzzlePoint;

    private int _enemyMask;

    // ------------------------------
    private void Awake()
    {
        _enemyMask = LayerMask.GetMask("Enemy");
    }
    private void OnEnable() => BindEvents();
    private void OnDisable() => UnbindEvents();
    // ------------------------------

    private bool Fire()
    {
        if (!_magazineController.TryFire()) return false;

        Debug.Log($"격발");

        Ray ray = new Ray(_muzzlePoint.position, _muzzlePoint.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, FIRE_MAX_DISTANCE, _enemyMask))
        {
            IDamageable target = hit.transform.GetComponentInParent<IDamageable>();

            if (hit.distance < INSTANCE_KILL_DISTANCE)
            {
                target.Damage(10);

                Debug.Log($"피해 10");
            }
            else
            {
                target.Damage(1);

                Debug.Log($"피해 1");
            }
        }

        return true;
    }

    private void BindEvents()
    {
        _gunController.OnActivate += Fire;
    }

    private void UnbindEvents()
    {
        _gunController.OnActivate -= Fire;
    }
}
