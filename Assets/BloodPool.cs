using UnityEngine;
using UnityEngine.Pool;

public class BloodPool : MonoBehaviour
{
    public GameObject prefab;

    private ObjectPool<GameObject> pool;

    private void Awake()
    {
        pool = new ObjectPool<GameObject>(
            CreateObject,
            OnTakeFromPool,
            OnReturnedToPool,
            OnDestroyPoolObject,
            false,   // collection check
            10,      // default capacity
            100       // max size
        );
    }

    GameObject CreateObject()
    {
        return Instantiate(prefab);
    }

    void OnTakeFromPool(GameObject obj)
    {
        obj.transform.localScale = Vector3.one;
        obj.SetActive(true);
    }

    void OnReturnedToPool(GameObject obj)
    {
        obj.SetActive(false);
    }

    void OnDestroyPoolObject(GameObject obj)
    {
        Destroy(obj);
    }

    public GameObject Get()
    {
        return pool.Get();
    }

    public void Release(GameObject obj)
    {
        pool.Release(obj);
    }
}