using UnityEngine;
using UnityEngine.UI;
public class Toggable : MonoBehaviour
{
    private bool showText;

    void Start()
    {
        
        showText = PlayerPrefs.GetInt("ShowText", 1) == 1;
    }

    public void ToggleText()
    {
        showText = !showText;
        
        PlayerPrefs.SetInt("ShowText", showText ? 1 : 0);
        PlayerPrefs.Save();
    }
    
}
// Credits for SpeedTutor for this line of code