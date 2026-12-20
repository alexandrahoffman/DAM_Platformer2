using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    int playerCoins = 0;
    public TextMeshProUGUI coinsText;
    
    public void AddCoin(int value)
    {

        playerCoins += value;
        coinsText.text = playerCoins.ToString();

        Debug.Log("Hai " + playerCoins + " monete!");
    }
    public int GetCoins()
    {
        return playerCoins;
    }
    public bool RemoveCoins(int quantity)
    {
        if (playerCoins >= quantity)
        {
            playerCoins -= quantity;
            return true;
        }
        else
            return false;
    }
}
