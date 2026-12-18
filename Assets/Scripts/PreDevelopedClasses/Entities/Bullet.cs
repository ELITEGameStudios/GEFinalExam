using UnityEngine;

public class Bullet : Entity
{
    [SerializeField] StateMachine stateMachine;
    [SerializeField] BulletState bulletBehaviour;
    [SerializeField] EffectFactory deathEffectFactory;

    public bool isFriendly;
    
    public int cooldown, damage;
    public void Propell()
    {
        stateMachine = new();
        bulletBehaviour = new BasicBulletState(this);
        stateMachine.Initialize(bulletBehaviour);
    }

    void FixedUpdate()
    {
        stateMachine.Periodic();
    }

    protected override void OnDeath()
    {
        deathEffectFactory.CreateObject();
        base.OnDeath();
    }
    protected override void OnCollisionWithEntity(Entity otherEntity, bool triggerCollision)
    {
        if(otherEntity is Player)
        {
            if(!isFriendly) otherEntity.TakeDamage(damage);
        }
        else if(isFriendly)
        {
            otherEntity.TakeDamage(damage);
        }

        (stateMachine.currentState as BulletState).AddContact();
    }

    protected override void OnSpawn()
    {
    }
}
