using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public int poolSize {get; private set;}
    public IFactory<IPoolable> factory;
    public IPoolable[] pool;
    public List<IPoolable> poolQueue;
    public bool initialized {get; private set;}

    public virtual void InitializePool(int size)
    {
        poolSize = size;

        poolQueue = new();

        for (int i = 0; i < poolSize; i++)
        {
            poolQueue.Add(factory.CreateObject());
        }

        initialized = true;
    }

    public virtual IPoolable GetFromPool()
    {
        IPoolable poolable = poolQueue[0];

        for (int i = 0; i < poolSize; i++)
        {
            if (!poolQueue[i].IsCurrentlyActive())
            {
                poolable = poolQueue[i];
                break;
            }
        }

        poolQueue.Remove(poolable);
        poolQueue.Add(poolable);
        poolable.Activate();

        return poolable;
    }
}
