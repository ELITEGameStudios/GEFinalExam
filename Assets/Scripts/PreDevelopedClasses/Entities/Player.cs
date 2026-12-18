using UnityEngine;

public class Player : Entity
{
    [SerializeField] private float maxXcoord = 5;
    [SerializeField] private Rigidbody2D rb;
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

    public void Shoot()
    {
        void OnShootInput()
        {
            if(CanShoot){}
        }
    }
}
