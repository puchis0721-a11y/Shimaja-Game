using UnityEngine;

public class song : MonoBehaviour
{
   private static song instance;
   
   public AudioClip FinalLevelMusic;
   public AudioClip menuMusic;
   public AudioClip gameMusic;
   private AudioSource audioSource;
   
   void Awake()
   {
      if (instance != null)
      {
         Destroy(gameObject);
         return;
      }

      instance = this;
      DontDestroyOnLoad(gameObject);
      
      audioSource = GetComponent<AudioSource>();

      PlayMenuMusic();
   }


   public void PlayMenuMusic()
   {
      audioSource.clip = menuMusic;
      audioSource.Play();
   }

   public void PlayGameMusic()
   {
      audioSource.clip = gameMusic;
      audioSource.Play();
   }

   public void StopMusic()
   {
      GetComponent<AudioSource>().Stop();
   }


   public void PlayFinalLevelMusic()
   {
      AudioSource audio = GetComponent<AudioSource>();

      audio.Stop();
      audio.clip = FinalLevelMusic;
      audio.Play();
   }
   
   // Credits for Brackeys for this line of code
}
