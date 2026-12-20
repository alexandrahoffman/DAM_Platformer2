using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class StupidEnemy : MonoBehaviour
{
    public float minX = 0;
    public float maxX = 4;
    public float speedX = 2;

    public Rigidbody2D body2D;
    bool isMovingRight;

    float currentSpeed = 0;
    SpriteRenderer renderer2d;
    private void Awake()
    {
        renderer2d = GetComponent<SpriteRenderer>();
    }
    protected void Start()
    {
        currentSpeed = speedX;
        isMovingRight = true;
    }
    protected void Update()
    {
        if (currentSpeed > 0 && transform.position.x > maxX)
        {
            currentSpeed = -speedX;
            if (renderer2d != null)
            renderer2d.flipX = true;
          
        }
        else if (currentSpeed < 0 && transform.position.x < minX)
        {
            currentSpeed = speedX;
            if (renderer2d != null)
            renderer2d.flipX = false;
        }
    }
    public virtual void FixedUpdate()
    {
        body2D.linearVelocityX = currentSpeed;
    }
    public void Die()
    {
Destroy(gameObject);
    }
}
