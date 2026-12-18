using UnityEngine;

public class Singleton<T> : MonoBehaviour
{
    public static T Instance {get; private set;}
    
}
