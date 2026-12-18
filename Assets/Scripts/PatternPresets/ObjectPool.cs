using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private int poolSize;
    [SerializeField] bool createPoolOnAwake;
    public bool initialized {get; private set;}

    [SerializeField] private IFactory<IPoolable> factory;
    [SerializeField] private List<IPoolable> pool;

    void Awake()
    {
        if(createPoolOnAwake) InitializePool(poolSize);
    }

    public virtual void InitializePool(int size, bool reset = false)
    {
        if(reset) EndPool(true);

        poolSize = size;
        if(poolSize < 1) poolSize = 1;

        pool = new();

        for (int i = 0; i < poolSize; i++)
        {
            pool.Add(factory.CreateObject());
            pool[i].Deactivate();
        }

        initialized = true;
    }

    public void ResetPool(int size = -1)
    {
        InitializePool(size == -1 ? poolSize : size, true);
    }

    public virtual IPoolable GetFromPool()
    {
        IPoolable poolable = pool[0];

        for (int i = 0; i < poolSize; i++)
        {
            if (!pool[i].IsCurrentlyActive())
            {
                poolable = pool[i];
                break;
            }
        }

        pool.Remove(poolable);
        pool.Add(poolable);
        poolable.Deactivate();

        return poolable;
    }

    public void EndPool(bool clearObjects = false)
    {
        if(!initialized) return;

        if (clearObjects)
        {
            for (int i = poolSize-1; i >= 0; i--)
            {
                pool[i].Dispose();
            }
        }
        
        pool.Clear();
        initialized = false;
    }

    public int GetPoolSize(){return poolSize;}
    public List<IPoolable> GetPool(){return pool;}
}
