using UnityEngine;

public class LobbyObjectController : MonoBehaviour
{
    // ------------------------------
    private void OnEnable() => BindEvents();
    private void OnDisable() => UnbindEvents();
    // ------------------------------

    private void Return()
    {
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
