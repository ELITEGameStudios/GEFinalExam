using UnityEngine;

[System.Serializable]
public abstract class BulletState : State
{
    protected float lifetime;
    protected float currentLifetime;
    protected int contacts, maxContacts;
    protected Bullet hostBullet;

    public BulletState(Bullet bullet, float lifetime = 4, int maxContacts = 1) : base()
    {
        hostBullet = bullet;

        this.lifetime = lifetime;
        this.maxContacts = maxContacts > 1 ? maxContacts : 1;
        
        contacts = 0;

    }

    public void AddContact()
    {
        contacts++;
    }

    public override void Begin(State previousState)
    {
        currentLifetime = lifetime;
        contacts = 0;
    }

    public override bool EndCondition()
    {
        return contacts >= maxContacts;
    }

    public override void End()
    {
        hostBullet.Die();
    }
}
