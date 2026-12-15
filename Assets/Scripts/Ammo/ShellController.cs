using UnityEngine;

public class ShellController : MonoBehaviour, IPoolable
{
    [SerializeField] private float _liveTime;

    public ObjectType Type
    {
        get
        {
            return ObjectType.Shell;
        }
    }

    // ------------------------------
    private void OnEnable()
    {
        Destroy(gameObject, _liveTime);
    }
    // ------------------------------
}
