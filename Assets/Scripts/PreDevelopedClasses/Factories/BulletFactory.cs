using UnityEngine;

public class BulletFactory : IFactory<IPoolable>
{
    public IPoolable bulletType;
    public Vector3 position;

    public override IPoolable CreateObject()
    {
        var newObj = IPoolable.Instantiate(bulletType, position, transform.rotation);
        return newObj;
    }
}
