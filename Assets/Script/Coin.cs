using System.Runtime.CompilerServices;
using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            UIManager uiManager = FindAnyObjectByType<UIManager>();
            if (uiManager != null)
            {
                uiManager.AddCoin(1);
            }
               
            Destroy(gameObject);
        }
        Debug.Log("Trigger");
    }
    private void OnTriggerExit2D(Collider2D collision)
    {

    }
    /*private void OnCollisionEnter2D(Collision2D collision)
   {

   }
   private void OnCollisionExit2D(Collision2D collision)
   {

   }*/
    void Start()
    {
        
    }


    void Update()
    {
        
    }
   
   
}
