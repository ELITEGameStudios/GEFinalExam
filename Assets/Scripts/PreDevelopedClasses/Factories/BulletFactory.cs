using UnityEngine;

public class BulletFactory : IFactory<Bullet>
{
    public Bullet bulletType;
    public Vector3 position;

    public override Bullet CreateObject()
    {
        var newObj = Bullet.Instantiate(bulletType, position, transform.rotation);
        return newObj;
    }
}
