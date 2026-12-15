using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class GunController : MonoBehaviour
{
    private const float CAN_GRAB_DISTANCE = 0.01f;
    private const float PUMP_SNAP_DISTANCE = 0.005f;

    [SerializeField] private XRGrabInteractable _grabInteractable;
    [SerializeField] private Transform _pump;
    [SerializeField] private float _maxDistance;

    private Vector3 _pumpInitPosition;
    private BoxCollider _pumpCollider;
    private bool _isPumpOpen;
    private IXRInteractor _gunHand;
    private IXRInteractor _pumpHand;
    private Vector3 _prevPumpHandLocalPosition;

    public event Action OnOpenPump;
    public event Action OnClosePump;
    public event Func<bool> OnActivate;
    public bool IsPumpOpen => _isPumpOpen;

    // ------------------------------
    private void Awake() => CachePump();
    private void OnEnable() => BindEvents();
    private void Update() => CheckGun();
    private void OnDisable() => UnbindEvents();
    // ------------------------------

    private void CheckGun()
    {
        IXRInteractor firstHand = null;
        if (0 <_grabInteractable.interactorsSelecting.Count)
        {
            firstHand = _grabInteractable.interactorsSelecting[0];
        }

        if (firstHand == null) return;

        _gunHand = firstHand;

        IXRInteractor secondHand = null;
        if (1 < _grabInteractable.interactorsSelecting.Count)
        {
            secondHand = _grabInteractable.interactorsSelecting[1];
        }

        if (_pumpHand == null)
        {
            if (secondHand != null && CanGrabPump(secondHand.transform.position))
            {
                _pumpHand = secondHand;

                Vector3 pumpHandPosition = secondHand.transform.position;
                _prevPumpHandLocalPosition = _pump.parent.InverseTransformPoint(pumpHandPosition);
            }
        }
        else
        {
            if (secondHand != null && CanGrabPump(_pumpHand.transform.position))
            {
                MovePump();
            }
            else
            {
                _pumpHand = null;
            }
        }

        if (_pump.localPosition.z - (_pumpInitPosition.z - _maxDistance) < PUMP_SNAP_DISTANCE && !_isPumpOpen)
        {
            OpenPump();
        }
        else if (_pumpInitPosition.z - _pump.localPosition.z < PUMP_SNAP_DISTANCE && _isPumpOpen)
        {
            ClosePump();
        }
    }

    private bool CanGrabPump(Vector3 handPosition)
    {
        Vector3 closestPumpPoint = _pumpCollider.ClosestPoint(handPosition);

        return Vector3.Distance(closestPumpPoint, handPosition) < CAN_GRAB_DISTANCE;
    }

    private void MovePump()
    {
        Vector3 pumpHandPosition = _pumpHand.transform.position;
        Vector3 pumpHandLocalPosition = _pump.parent.InverseTransformPoint(pumpHandPosition);

        float deltaZ = pumpHandLocalPosition.z - _prevPumpHandLocalPosition.z;
        float nextZ = Mathf.Clamp(_pump.localPosition.z + deltaZ, _pumpInitPosition.z - _maxDistance, _pumpInitPosition.z);

        _pump.localPosition = new Vector3(_pump.localPosition.x, _pump.localPosition.y, nextZ);

        _prevPumpHandLocalPosition = pumpHandLocalPosition;
    }

    private void OpenPump()
    {
        _isPumpOpen = true;
        (_pumpHand as XRBaseInputInteractor).SendHapticImpulse(0.3f, 0.1f);
        OnOpenPump?.Invoke();
    }

    private void ClosePump()
    {
        _isPumpOpen = false;
        (_pumpHand as XRBaseInputInteractor).SendHapticImpulse(0.3f, 0.1f);
        OnClosePump?.Invoke();
    }

    private void OnActivated(ActivateEventArgs args)
    {
        if(args.interactorObject == _gunHand)
        {
            if (OnActivate?.Invoke() == true)
            {
                (_gunHand as XRBaseInputInteractor).SendHapticImpulse(1f, 0.1f);
                (_pumpHand as XRBaseInputInteractor)?.SendHapticImpulse(0.5f, 0.1f);
            }
            else
            {
                (_gunHand as XRBaseInputInteractor).SendHapticImpulse(0.3f, 0.05f);
            }
        }
    }

    private void CachePump()
    {
        _pumpInitPosition = _pump.localPosition;
        _pumpCollider = _pump.GetComponent<BoxCollider>();
    }

    private void BindEvents()
    {
        _grabInteractable.activated.AddListener(OnActivated);
    }

    private void UnbindEvents()
    {
        _grabInteractable.activated.RemoveListener(OnActivated);
    }
}
