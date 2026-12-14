using UnityEngine;

public class Victor : MonoBehaviour
{
    public AudioSource victoryAudio;

    void Start()
    {
        song music = FindObjectOfType<song>();

        if (music != null)
        {
            music.StopMusic();
        }
        victoryAudio.Play();
    }
}
// Credits for Brackeys for this line of code