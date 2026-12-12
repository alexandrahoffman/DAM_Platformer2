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
    private void Start()
    {
        currentSpeed = speedX;
        isMovingRight = true;
    }
    private void Update()
    {
        if (isMovingRight && transform.position.x > maxX)
        {
            currentSpeed = -speedX;
            isMovingRight = false;
        }
        else if (!isMovingRight && transform.position.x < minX)
        {
            currentSpeed = speedX;
            isMovingRight = true;
        }
    }
    public void FixedUpdate()
    {
        body2D.linearVelocityX = currentSpeed;
    }
    public void Die()
    {
Destroy(gameObject);
    }
}
