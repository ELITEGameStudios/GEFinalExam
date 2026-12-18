using UnityEngine;

public class Player : Entity
{
    [SerializeField] private float maxXcoord = 5;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private BulletFactory bulletFactory;
    [SerializeField] private float cooldownTimer;
    private bool CanShoot {get {return cooldownTimer <= 0;}}

    protected override void OnSpawn()
    {
        
    }

    void Update()
    {
        cooldownTimer -= Time.deltaTime;
    }


    void FixedUpdate()
    {
        var strafeInput = InputManager.Instance.MoveInput().x;
        transform.position += Vector3.right * maxXcoord * Time.fixedDeltaTime;
    }

    void OnShootInput()
    {
        if(CanShoot){}
    }
    public void Shoot()
    {
        var bullet = bulletFactory.CreateObject();
        cooldownTimer = bullet.cooldown;
    }
}
