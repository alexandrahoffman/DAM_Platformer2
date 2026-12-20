using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class BirdEnemy : MonoBehaviour

{
    public Transform playerTransform;
    public Rigidbody2D body2D;
    public List<Transform> pathNodes;
    int targetIndex = 0;
    public float pathSpeed = 5;
    public float sightDistance = 3;
    bool playerInsight = false;

    public void Update()
    {
        playerInsight = (playerTransform!= null && Vector2.Distance(transform.position, playerTransform.position) < sightDistance);

        //if (Vector2.Distance(transform.position, playerTransform.position) < sightDistance)
        //playerInsight = true;
        //else playerInsight = false;

        if (!playerInsight && Vector2.Distance(pathNodes[targetIndex].position, transform.position) < 0.4f)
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

        if (playerInsight)
        
            targetPosition = playerTransform.position;
        
        else
        
            targetPosition = pathNodes[targetIndex].position;
        

        float speedX;
        float speedY;
        
        
            if (Mathf.Abs(transform.position.x - targetPosition.x) < 0.1f)
                speedX = 0;
            else if (transform.position.x > targetPosition.x)
                speedX = -pathSpeed;
            else
                speedX = pathSpeed;

            if (Mathf.Abs(transform.position.y - targetPosition.y) < 0.1f)
                speedY = 0;

            else if (transform.position.y > targetPosition.y)
                speedY = -pathSpeed;
            else
                speedY = pathSpeed;
            body2D.linearVelocity = new Vector2(speedX, speedY);
        }
     

    }

