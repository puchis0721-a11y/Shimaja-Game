using UnityEngine;
using UnityEngine.SceneManagement; 


public class Retry : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
           string lastLevel = PlayerPrefs.GetString("LastLevel", "Level 2");



           if (lastLevel != "Level 10")
           {
               FindFirstObjectByType<song>().PlayGameMusic();
           }
           SceneManager.LoadScene(lastLevel);
           
           
        }
    }
    
}
// Credits for Game Code Library for the music code