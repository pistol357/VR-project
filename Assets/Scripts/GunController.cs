using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class GunController : MonoBehaviour
{
    private const float CAN_GRAB_DISTANCE = 0.01f;

    [SerializeField] private XRGrabInteractable _grabInteractable;
    [SerializeField] private GameObject _pump;
    [SerializeField] private float _maxDistance;

    private Vector3 _pumpInitPosition;
    private BoxCollider _pumpCollider;
    private IXRInteractor _pumpHand;
    private Vector3 _prevPumpHandPosition;

    // ------------------------------
    private void Awake() => CachePump();
    private void Update()
    {
        CheckPump();
    }
    // ------------------------------

    private void CheckPump()
    {
        IXRInteractor secondHand = null;
        if (_grabInteractable.interactorsSelecting.Count >= 2)
        {
            secondHand = _grabInteractable.interactorsSelecting[1];
        }

        if (_pumpHand == null)
        {
            if (secondHand != null && CanGrabPump(secondHand.transform.position))
            {
                _pumpHand = secondHand;
                _prevPumpHandPosition = secondHand.transform.position;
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
    }

    private bool CanGrabPump(Vector3 handPosition)
    {
        Vector3 closestPumpPoint = _pumpCollider.ClosestPoint(handPosition);

        return Vector3.Distance(closestPumpPoint, handPosition) < CAN_GRAB_DISTANCE;
    }

    private void MovePump()
    {
        Vector3 pumpHandPosition = _pumpHand.transform.position;
        Vector3 pumpHandLocalPosition = _pump.transform.parent.InverseTransformPoint(pumpHandPosition);
        Vector3 prevPumpHandLocalPosition = _pump.transform.parent.InverseTransformPoint(_prevPumpHandPosition);
        float deltaX = pumpHandLocalPosition.x - prevPumpHandLocalPosition.x;
        float nextX = Mathf.Clamp(_pump.transform.localPosition.x + deltaX,
            _pumpInitPosition.x,
            _pumpInitPosition.x + _maxDistance);
        
        _pump.transform.localPosition = new Vector3(nextX,
            _pump.transform.localPosition.y,
            _pump.transform.localPosition.z
            );

        _prevPumpHandPosition = _pumpHand.transform.position;
    }

    private void CachePump()
    {
        _pumpInitPosition = _pump.transform.localPosition;
        _pumpCollider = _pump.GetComponent<BoxCollider>();
    }
}
