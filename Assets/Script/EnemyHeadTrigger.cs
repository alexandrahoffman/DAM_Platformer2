using UnityEngine;

public class TriggerEnter : MonoBehaviour
{
    public StupidEnemy owner;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            owner.Die();
        }    
    }
}
