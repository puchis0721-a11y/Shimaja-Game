using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Audio;
using System.Collections.Generic;
public class settingvolume : MonoBehaviour
{
   public AudioMixer mixer;
   public Slider volumeSlider;

   void Start()
   {
      volumeSlider.onValueChanged.AddListener(SetVolume);
      LoadSettings();
   }

   void LoadSettings()
   {
      float volume = PlayerPrefs.GetFloat("volume");
      
      SetVolume(volume);
   }

   public void SetVolume(float value)
   {
      mixer.SetFloat("volume", value);
      volumeSlider.value = value;
      PlayerPrefs.SetFloat("volume", value);
   }
}
// credits for Unity Unlocked for this line of code!