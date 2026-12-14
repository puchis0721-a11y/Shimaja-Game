using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Return : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            
            song music = FindObjectOfType<song>();
            if (music != null)
            {
                music.PlayMenuMusic();
            }
            SceneManager.LoadScene("Menu");
        }
    }
}
