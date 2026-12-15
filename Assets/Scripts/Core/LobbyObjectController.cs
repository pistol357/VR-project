using UnityEngine;

public class LobbyObjectController : MonoBehaviour
{
    // ------------------------------
    private void Start() => BindEvents();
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
        GameManager.Instance.OnGameStart -= Return;
    }
}
