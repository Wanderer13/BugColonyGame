using UnityEngine;
using Zenject;
using System.Collections.Generic;

public class MonoPool<T> where T : Component
{
    private readonly DiContainer _container;
    private readonly T _prefab;
    private readonly Transform _parent;

    private readonly Stack<T> _pool = new();

    public MonoPool(DiContainer container, T prefab, Transform parent, int initialSize = 0)
    {
        _container = container;
        _prefab = prefab;
        _parent = parent;

        if (initialSize > 0)
        {
            Prewarm(initialSize);
        }
    }

    public void Prewarm(int count)
    {
        for (int i = 0; i < count; i++)
        {
            var item = _container.InstantiatePrefabForComponent<T>(_prefab, _parent);
            item.gameObject.SetActive(false);
            _pool.Push(item);
        }
    }

    public T Get()
    {
        T item;

        if (_pool.Count > 0)
        {
            item = _pool.Pop();
        }
        else
        {
            item = _container.InstantiatePrefabForComponent<T>(_prefab, _parent);
        }

        item.gameObject.SetActive(true);

        if (item is IPoolable poolable)
        {
            poolable.OnSpawned();
        }

        return item;
    }

    public void Release(T item)
    {
        if (item is IPoolable poolable)
        {
            poolable.OnDespawned();
        }

        item.gameObject.SetActive(false);
        _pool.Push(item);
    }
}