using UnityEngine;
using UnityEngine.Pool;

public class Spawner<T> : MonoBehaviour where T : PoolObject
{
    [SerializeField] private T _prefab;
    [SerializeField] private int _defaultCapacity = 30;
    [SerializeField] private int _maxSize = 100;

    protected ObjectPool<T> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<T>(
            Create,
            OnGet,
            OnRelease,
            OnDestroyed,
            true,
            _defaultCapacity,
            _maxSize);
    }

    public virtual T Spawn()
    {
        return _pool.Get();
    }

    public T Spawn(Vector3 position, Quaternion rotation)
    {
        T poolObject = _pool.Get();
        poolObject.transform.SetPositionAndRotation(position, rotation);

        return poolObject;
    }

    protected virtual void Subscription(T poolObject) { }

    protected virtual void Unsubscription(T poolObject) { }

    protected void Release(T poolObject)
    {
        _pool.Release(poolObject);
    }

    private T Create()
    {
        T poolObject = Instantiate(_prefab);
        Subscription(poolObject);

        return poolObject;
    }

    private void OnGet(T poolObject)
    {
        poolObject.Activate();
    }

    private void OnRelease(T poolObject)
    {
        poolObject.Deactivate();
    }

    private void OnDestroyed(T poolObject)
    {
        Unsubscription(poolObject);
        Destroy(poolObject.gameObject);
    }
}