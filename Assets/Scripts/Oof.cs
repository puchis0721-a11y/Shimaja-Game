using UnityEngine;
using UnityEngine.SceneManagement;
public class Oof : MonoBehaviour
{
    private void OnCollisionEnter2D (Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerPrefs.SetString("LastLevel", SceneManager.GetActiveScene().name);
            
            PlayerPrefs.Save();
            FindAnyObjectByType<song>().StopMusic();
            SceneManager.LoadScene("Game Over");
        }
    }
}

// Credits for xxRafael Productions for the relaod script!