using UnityEngine;
using UnityEngine.SceneManagement;

public class Luigi : MonoBehaviour
{
    public string levelName = "";
    public int teleportCost = 5;
    public UIManager uiManager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            if (uiManager.GetCoins() >= 5 && uiManager.RemoveCoins(5))
            {
                SceneManager.LoadScene(levelName);
            }

        }
        else
        {
            Debug.Log("NON HAI ABBASTANZA SOLDI! ");
        }
    
        }
    }

