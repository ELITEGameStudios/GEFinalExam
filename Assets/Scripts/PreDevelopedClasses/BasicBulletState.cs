using UnityEngine;

[System.Serializable]
public class BasicBulletState : BulletState
{
    [SerializeField] float speed;

    public BasicBulletState(Bullet bullet, float speed = 3, float lifetime = 4, int maxContacts = 1) : base(bullet, lifetime, maxContacts)
    {
        this.speed = speed;    
    }

    public override void Periodic()
    {
        hostBullet.transform.position += speed * Time.fixedDeltaTime * Vector3.up;
    }

}
