using UnityEngine;

public class Final : MonoBehaviour
{
   void Start()
   {
      song music = FindObjectOfType<song>();

      if (music != null)
      {
         music.PlayFinalLevelMusic();
      }
   }
}
// Credits for Brackeys for this line of code
