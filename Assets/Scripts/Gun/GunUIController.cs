using TMPro;
using UnityEngine;

public class GunUIController : MonoBehaviour
{
    [SerializeField] private MagazineController _magazine;
    [SerializeField] private TextMeshProUGUI _magazineUI;
    [SerializeField] private TextMeshProUGUI _chamberUI;

    // ------------------------------
    private void OnEnable() => BindEvents();
    private void OnDisable() => UnbindEvents();
    // ------------------------------

    private void RefreshMagazineUI(int ammo)
    {
        _magazineUI.text = $"{ammo} / {_magazine.MaxMagazineAmmo}";
    }

    private void RefreshChamberUI(bool isLoaded)
    {
        string text = "";
        if (isLoaded)
        {
            text = "Loaded";
        }

        _chamberUI.text = text;
    }

    private void BindEvents()
    {
        _magazine.OnMagazineChanged += RefreshMagazineUI;
        _magazine.OnChamberChanged += RefreshChamberUI;
    }

    private void UnbindEvents()
    {
        _magazine.OnMagazineChanged -= RefreshMagazineUI;
        _magazine.OnChamberChanged -= RefreshChamberUI;
    }
}
