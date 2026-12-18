using UnityEngine;

public class ObjectPool<T>
{
    public int poolSize {get; private set;}
    public T[] pool;

    public virtual void InitializePool(int size)
    {
        poolSize = size;

        pool = new T[poolSize];
        for (int i = 0; i < poolSize; i++)
        {
            // if(T is )
        }
    }
}
