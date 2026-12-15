using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    private const int INIT_POOL_SIZE = 5;

    [SerializeField] private List<GameObject> _prefabList;

    private static ObjectPool _instance;
    private Dictionary<ObjectType, Stack<GameObject>> _poolDict;
    private Stack<GameObject> _pool;
    private int _poolSize;

    public static ObjectPool Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<ObjectPool>();
            }

            return _instance;
        }
    }

    // ------------------------------
    private void Awake() => SetSingleton();
    private void Start() => CreatePool();
    // ------------------------------

    /*
    public IPoolable Take()
    {

    }
    */

    public void Return(GameObject gO)
    {

    }

    private void SetSingleton()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    private void CreatePool()
    {
        for (int i = 0; i < _prefabList.Count; i++)
        {
            Stack<GameObject> pool = new Stack<GameObject>(INIT_POOL_SIZE);

            for (int j = 0; j < INIT_POOL_SIZE; j++)
            {
                GameObject go = Instantiate(_prefabList[i]);
                go.SetActive(false);

                _pool.Push(go);
            }

            _poolDict = new();
        }
    }
}
