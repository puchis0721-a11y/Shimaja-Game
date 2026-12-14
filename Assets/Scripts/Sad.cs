using UnityEngine;

public class Sad : MonoBehaviour
{
    public AudioSource GameOverAudio;

    void Start()
    {
        GameOverAudio.Play();
    }
}
