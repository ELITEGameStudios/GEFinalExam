using UnityEngine;

public class Player : Entity
{
    [SerializeField] private float maxXcoord = 5;
    [SerializeField] private Rigidbody2D rb;
    protected override void OnSpawn()
    {
        
    }

    void Update()
    {
        
    }

    void FixedUpdate()
    {
        var strafeInput = InputManager.Instance.MoveInput().x;

        transform.position += Vector3.right * maxXcoord * Time.fixedDeltaTime;
    }
}
