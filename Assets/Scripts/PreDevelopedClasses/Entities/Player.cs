using UnityEngine;

public class Player : Entity
{
    public float speed;
    [SerializeField] private float maxXcoord = 5;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private BulletFactory bulletFactory;
    [SerializeField] private float cooldownTimer;
    private bool CanShoot {get {return cooldownTimer <= 0;}}

    protected override void OnSpawn()
    {
        InputManager.Instance.shootAction += OnShootInput;
    }

    void Update()
    {
        cooldownTimer -= Time.deltaTime;
    }


    void FixedUpdate()
    {
        var strafeInput = InputManager.Instance.MoveInput();
        transform.position += Vector3.right * strafeInput * speed * Time.fixedDeltaTime;
        transform.position = 
            new Vector3(
                Mathf.Clamp(transform.position.x, -maxXcoord, maxXcoord),
                transform.position.y,
                transform.position.z
            );
    }

    void OnShootInput()
    {
        if(CanShoot){Shoot();}
    }

    protected override void OnDeath()
    {
        InputManager.Instance.shootAction -= OnShootInput;
    }
    public void Shoot()
    {
        Debug.Log("Shooting!");
        var bullet = GameManager.Instance.bulletPool.GetFromPool() as Bullet;
        bullet.Propell();
        cooldownTimer = bullet.cooldown;
    }
}
