using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices;

public class AudioManagerToJS : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void SendAudioToJS(string audioName);

    [DllImport("__Internal")]
    private static extern void PauseAudioToJS();

    public static AudioManagerToJS Instance;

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


    public void AudioToJS(string audioName)
    {
        if (!Application.isEditor)
        {
            SendAudioToJS(audioName);
        }
        else
        {
            Debug.Log("Playing :"+audioName);
        }
    }

    public void PausAudioToJS()
    {
        if (!Application.isEditor)
        {
            PauseAudioToJS();
        }
        else
        {
           // Debug.Log("Audio Paused");
        }
    }

}
