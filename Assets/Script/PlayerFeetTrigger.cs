using System.Buffers;
using UnityEngine;

public class PlayerFeetTrigger : MonoBehaviour
{
    public Player owner;
    float activePlatforms = 0;
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Platform")
        {
            activePlatforms ++;
            owner.SetGrounded(true); 
        }
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Platform")
        {
            activePlatforms --;
            if (activePlatforms <= 0)
            owner.SetGrounded(false);
        }
    }
}
