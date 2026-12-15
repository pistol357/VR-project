using UnityEngine;

public class AmmoController : MonoBehaviour, IPoolable
{
    public ObjectType Type
    {
        get
        {
            return ObjectType.Ammo;
        }
    }
}
