using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    public bool teleportToNewLevel = false;
    public string levelName = "";
    public Vector3 teleportPosition;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player" || collision.tag == "Enemy")
        {
            if (teleportToNewLevel)
            {
                if (collision.tag == "Player")
                {
                    SceneManager.LoadScene(levelName);
                }
            }
            else
            {
                collision.gameObject.transform.position = teleportPosition;
            }
        }
    }
}