using System.Collections.Generic;
using UnityEngine;

public abstract class Pool<T> : MonoBehaviour where T : Component
{
    [SerializeField] private T _prefab;
    [SerializeField, Min(0)] private int _initialCount;

    private readonly Queue<T> _pool = new();
    private readonly HashSet<T> _available = new();

    private void Awake()
    {
        Prewarm();
    }

    public virtual T Get()
    {
        if (_pool.Count == 0)
            Create();

        T item = _pool.Dequeue();
        _available.Remove(item);
        item.gameObject.SetActive(true);
        return item;
    }

    public void Release(T item)
    {
        if (_available.Add(item) == false)
            return;

        item.gameObject.SetActive(false);
        _pool.Enqueue(item);
    }

    protected virtual T CreateInstance()
    {
        return Instantiate(_prefab, transform);
    }

    private void Prewarm()
    {
        while (_pool.Count < _initialCount)
            Create();
    }

    private void Create()
    {
        Release(CreateInstance());
    }
}
