using UnityEngine;

public class Singleton : MonoBehaviour
{
    public static Singleton Instance {get; private set;}

    void Awake()
    {
        Initialize();
    }

    protected virtual void Initialize()
    {
        if(Instance == null) Instance = this;
        else if (Instance != this) Destroy(this);
    }     
}
