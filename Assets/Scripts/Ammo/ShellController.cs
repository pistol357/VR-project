using UnityEngine;

public class ShellController : MonoBehaviour
{
    [SerializeField] private float _liveTime;

    // ------------------------------
    private void OnEnable()
    {
        Destroy(gameObject, _liveTime);
    }
    // ------------------------------
}
