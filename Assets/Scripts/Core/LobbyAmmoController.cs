using UnityEngine;

public class LobbyAmmoController : MonoBehaviour
{
    [SerializeField] private PlayerController _player;

    // ------------------------------
    private void OnEnable() => BindEvents();
    private void OnDisable() => UnbindEvents();
    // ------------------------------

    private void Return()
    {
        _player.Damage(1);
        Destroy(gameObject);
    }

    private void BindEvents()
    {
        GameManager.Instance.OnGameStart += Return;
    }

    private void UnbindEvents()
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.OnGameStart -= Return;
    }
}
