using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Visibility : MonoBehaviour
{
    public TMP_Text[] leveltexts;

    void Start()
    {
        bool showText = PlayerPrefs.GetInt("ShowText", 1) == 1;

        foreach (TMP_Text text in leveltexts)
        {
            text.enabled = showText;
        }
    }
}

// Credits for SpeedTutor for this line of code
