using UnityEngine;

public abstract class Entity : IPoolable
{
    protected int health, maxHealth;

    public delegate void EventDelegate();
    public event EventDelegate DeathEvent, SpawnEvent;

    public override void Activate()
    {
        SpawnEvent?.Invoke();
        OnSpawn();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if(health <= 0)
        {
            Die();
        }
        else
        {
            OnTakeDamage(damage);
        }
    }

    public void Die()
    {
        DeathEvent?.Invoke();
        OnDeath();
        Deactivate();
    }

    protected abstract void OnSpawn();
    protected virtual void OnTakeDamage(int damage) {}
    protected virtual void OnDeath() {gameObject.SetActive(false);}
    protected virtual void OnHeal(int healthGained) {}
    
    public void SetHealth(int newHealth){
        health = newHealth > maxHealth ? maxHealth : health;
    }
    public void SetMaxHealth(int newMaxHealth){
        maxHealth = newMaxHealth > 0 ? newMaxHealth : 1;
    }
    public void Heal(int health)
    {
        var oldHealth = this.health;
        this.health += health >= 0 ? health : 0;
        if(this.health > maxHealth){this.health = maxHealth;}

        OnHeal(this.health - oldHealth);
    }

    public int GetHealth(){
        return health;
    }
    public int GetMaxHealth(){
        return maxHealth;
    }
    public bool IsAlive(){
        return health > 0 && isPoolActive;
    }

    protected virtual void OnCollisionWithEntity(Entity otherEntity, bool triggerCollision) {}

    void OnTriggerEnter2D(Collider2D col)
    {
        var otherEntity = col.gameObject.GetComponent<Entity>();
        if (otherEntity != null)
        {
            OnCollisionWithEntity(otherEntity, true);
        }
    }
    void OnCollisionEnter2D(Collision2D col)
    {
        var otherEntity = col.gameObject.GetComponent<Entity>();
        if (otherEntity != null)
        {
            OnCollisionWithEntity(otherEntity, false);
        }
    }
}
