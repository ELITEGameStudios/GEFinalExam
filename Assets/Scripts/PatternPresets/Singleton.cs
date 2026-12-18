using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;
    public static T Instance 
    {
        get
        {    
            _instance ??= FindFirstObjectByType<T>();
            if (_instance == null)
            {
                GameObject singleton = new GameObject{ name = typeof(T).Name };
                _instance = singleton.AddComponent<T>();
            }
            return _instance;
            
        }
    }
}
