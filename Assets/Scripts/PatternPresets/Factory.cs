
using UnityEngine;

public abstract class IFactory<T> : MonoBehaviour
{
    public abstract T CreateObject(); 
}
