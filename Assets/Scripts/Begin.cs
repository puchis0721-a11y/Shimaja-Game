using UnityEngine;
using UnityEngine.SceneManagement;


public class Begin : MonoBehaviour
{
    public void OnStartClick()
    {
        FindAnyObjectByType<song>().PlayGameMusic();
        SceneManager.LoadScene("level 1");
    }
    // Credits for Game Code library for this script of code!
    
    
    public void OnSettingsClick()
    {
        SceneManager.LoadScene("Settings");
        
    }
    public void OnCreditsClick()
    {
        SceneManager.LoadScene("Credits");
        
    }
    public void OnReturnClick()
    {
        SceneManager.LoadScene("Menu");
        
    }
}
