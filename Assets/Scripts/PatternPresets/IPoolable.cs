using UnityEngine;

public abstract class IPoolable : MonoBehaviour
{
    public bool isPoolActive;
    public virtual bool IsCurrentlyActive() {return isPoolActive;}
    public virtual void Activate() {isPoolActive = true;}
    public virtual void Deactivate() {isPoolActive = false;}
    public virtual void Dispose() {Destroy(gameObject);}
}
