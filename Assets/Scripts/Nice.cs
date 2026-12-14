using UnityEngine;
using UnityEngine.SceneManagement;

public class Nice : MonoBehaviour
{
public string NextLevel;
    private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            }
        }
}
