using UnityEngine;
using UnityEngine.SceneManagement;


public class Ouch : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            
            PlayerPrefs.SetString("LastLevel", SceneManager.GetActiveScene().name);

            PlayerPrefs.Save();
            FindAnyObjectByType<song>().StopMusic();
            SceneManager.LoadScene("Game Over");
        }
    }
    
}
