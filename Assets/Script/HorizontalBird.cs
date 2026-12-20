using UnityEngine;

public class HorizontalBird : StupidEnemy
{

    public float oscillationTime = 1;
    public float oscillationSpeed = 2;

    float waveTimer = 0.5f;
  
    bool oscillationUp = true;

   
    public float minX = 0;
    public float maxX = 4;
    public float speedX = 2;
    float currentSpeed = 0;

    private void Start()
    {
        currentSpeed = speedX;
    
    }
    private void Update()
    {
        if (currentSpeed > 0 && transform.position.x > maxX)
        {
            currentSpeed = -speedX;
         
        }
        else if (currentSpeed  < 0 && transform.position.x < minX)
        {
            currentSpeed = speedX;
        }
    }
    
    public override void FixedUpdate()
    {
        base.FixedUpdate();
        waveTimer += Time.fixedDeltaTime;
        if (waveTimer >= oscillationTime)
        {
            waveTimer = 0;
            oscillationUp = !oscillationUp;
        }
          if (oscillationUp )
        body2D.linearVelocityY = 2;
        else
        body2D.linearVelocityY = -2;
        body2D.linearVelocityX = currentSpeed;
    }
}
