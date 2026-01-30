using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManagerPlayer : MonoBehaviour
{
    public MarksAssets.VideoPlayerWebGL.VideoPlayerWebGL audioPlayer;

    public static AudioManagerPlayer Instance;
    public void Awake()
    {
        //Making Singleton

        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    public void playAudio(string URL)
    {
        audioPlayer.URL = URL;
        audioPlayer.gameObject.SetActive(true);       
      //  audioPlayer.Play();
    }

    public void stopAudio()
    {
        audioPlayer.gameObject.SetActive(false);     
        audioPlayer.Stop();
    }

    public void pauseAudio()
    {
       
        audioPlayer.Pause();
    }
}
