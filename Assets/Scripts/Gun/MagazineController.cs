using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class MagazineController : MonoBehaviour
{
    [SerializeField] private GunController _gunController;
    [SerializeField] private XRSocketInteractor _ammoSocket;
    [SerializeField] private GameObject _chamber;
    [SerializeField] private GameObject _ammoPrefab;
    [SerializeField] private GameObject _shellPrefab;
    [SerializeField] private int _maxMagazineAmmo;
    [SerializeField] private int _currentMagazineAmmo;
    [SerializeField] private bool _isLoaded;

    private bool _isChamberEmpty = true;

    public event Action<int> OnMagazineChanged;
    public event Action<bool> OnChamberChanged;
    public int MaxMagazineAmmo => _maxMagazineAmmo;

    // ------------------------------
    private void OnEnable() => BindEvents();
    private void Start() => RefreshUI();
    private void Update() => UpdateAmmoSocket();
    private void OnDisable() => UnbindEvents();
    // ------------------------------

    private void UpdateAmmoSocket()
    {
        if (!_gunController.IsPumpOpen
            && _currentMagazineAmmo < _maxMagazineAmmo)
        {
            _ammoSocket.socketActive = true;
        }
        else
        {
            _ammoSocket.socketActive = false;
        }
    }

    private void OpenPump()
    {
        if (!_isChamberEmpty)
        {
            ClearChamber();
        }

        OnChamberChanged?.Invoke(_isLoaded);
    }

    private void ClearChamber()
    {
        GameObject ammo;
        if (_isLoaded)
        {
            ammo = Instantiate(_ammoPrefab, _chamber.transform.position, _chamber.transform.rotation);
        }
        else
        {
            ammo = Instantiate(_shellPrefab, _chamber.transform.position, _chamber.transform.rotation);
        }

        ammo.GetComponent<Rigidbody>().AddForce(_chamber.transform.right * 2, ForceMode.Impulse);

        _isChamberEmpty = true;
        _isLoaded = false;

        Debug.Log($"약실 비움. 남은 탄 : {_currentMagazineAmmo}");
    }

    private void ClosePump()
    {
        if (0 < _currentMagazineAmmo)
        {
            _currentMagazineAmmo--;
            _isLoaded = true;
            _isChamberEmpty = false;
        }

        OnMagazineChanged?.Invoke(_currentMagazineAmmo);
        OnChamberChanged?.Invoke(_isLoaded);

        Debug.Log($"장전. 남은 탄 : {_currentMagazineAmmo}");
    }

    public void InsertAmmo()
    {
        IXRInteractable ammo = _ammoSocket.interactablesSelected[0];
        Destroy(ammo.transform.gameObject);

        _currentMagazineAmmo++;

        OnMagazineChanged?.Invoke(_currentMagazineAmmo);

        Debug.Log($"삽탄. 남은 탄 : {_currentMagazineAmmo}");
    }

    public bool TryFire()
    {
        if (!_isLoaded || _gunController.IsPumpOpen) return false;

        _isLoaded = false;

        OnChamberChanged?.Invoke(_isLoaded);

        return true;
    }

    private void BindEvents()
    {
        _gunController.OnOpenPump += OpenPump;
        _gunController.OnClosePump += ClosePump;
    }

    private void UnbindEvents()
    {
        _gunController.OnOpenPump -= OpenPump;
        _gunController.OnClosePump -= ClosePump;
    }

    private void RefreshUI()
    {
        OnMagazineChanged?.Invoke(_currentMagazineAmmo);
        OnChamberChanged?.Invoke(_isLoaded);
    }
}
