
using System.Collections.Generic;
using UnityEngine;

public abstract class PoolComponent<T> : MonoBehaviour, IPool<T>
{
    [SerializeField] private int initialCount;

    private Queue<T> _instances = new();

    private void Awake()
    {
        for(int i=0; i<initialCount; i++)
        {
            T instance = OnCreate();
            Release(instance);
        }
    }

    public void Clear()
    {
        foreach(var element in _instances)
            OnClear(element);
    }

    public void Release(T obj)
    {
        if(obj == null)
            return;

        _instances.Enqueue(obj);
        OnRelease(obj);
    }

    public T Get()
    {
        if(!_instances.TryDequeue(out var instance))
            instance = OnCreate();

        OnGet(instance);
        return instance;
    }

    protected abstract T OnCreate();
    protected abstract void OnRelease(T obj);
    protected abstract void OnClear(T obj);
    protected abstract void OnGet(T obj);
}