using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class BirdEnemy : MonoBehaviour
{
    public Rigidbody2D body2D;
    public List<Transform> pathNodes;
    int targetIndex = 0;

    public void Update()
    {
        if (Vector2.Distance(pathNodes[targetIndex].position, transform.position) < 0.4f)
        {
            targetIndex++;
            if (targetIndex >= pathNodes.Count)
            {
                targetIndex = 0;
            }
        }
    }
    public void FixedUpdate()
    {
        Vector2 targetPosition = pathNodes[targetIndex].position;
        float speedX;
        float speedY;

        if (transform.position.x > targetPosition.x)
            speedX = -5;
        else
            speedX = 5;
        if (transform.position.y > targetPosition.y)
            speedY = -5;
        else
            speedY = 5;
        body2D.linearVelocity = new Vector2(speedX, speedY);
    }

}
