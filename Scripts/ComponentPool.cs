using UnityEngine;
using System.Collections.Generic;

public class ComponentPool<T> where T : Component
{
    private HashSet<T> cache = new HashSet<T>();

    T CreateNewComponent ()
    {
        T comp = new GameObject($"Cached{nameof(T)}_{cache.Count}").AddComponent<T>();
        cache.Add(comp);
        return comp;
    }

    public T Get ()
    {
        foreach(T comp in cache)
        {
            if(!comp.gameObject.activeSelf)
            {
                comp.gameObject.SetActive(true);
                return comp;
            }
        }

        return CreateNewComponent();
    }

    public void Dispose (T comp)
    {
        if(!cache.Contains(comp))
            return;

        comp.transform.parent = null;
        comp.gameObject.SetActive(false);
    }
}

