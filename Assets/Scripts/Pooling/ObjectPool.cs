using System.Collections.Generic;
using UnityEngine;

// OBJECT POOL: my own version, adapted from SimplePool in Coin Collector.
// All the objects are made once at the start and turned off.
// Get() turns one on. To give it back, the object just turns itself off.
// Used for: player bullets, alien bullets and explosions.
public class ObjectPool<T> where T : Component
{
    private List<T> items = new List<T>();

    public ObjectPool(T prefab, int size)
    {
        Transform holder = new GameObject(prefab.name + " Pool").transform;

        for (int i = 0; i < size; i++)
        {
            T item = Object.Instantiate(prefab, holder);
            item.gameObject.SetActive(false);
            items.Add(item);
        }
    }

    // Returns a free object, or null if they are all being used.
    public T Get(Vector3 position)
    {
        foreach (T item in items)
        {
            if (!item.gameObject.activeSelf)
            {
                item.transform.position = position;
                item.gameObject.SetActive(true);
                return item;
            }
        }
        return null;
    }
}
