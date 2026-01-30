using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class FiveS_AudioManager : MonoBehaviourPun
{
    public static FiveS_AudioManager Instance;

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


    public AudioClip congratulations;
    public AudioClip countdown;
    public AudioClip hint;
    public AudioClip IncompleteStage;
    public AudioClip ItemDrop;
    public AudioClip ItemPickup;
    public AudioClip lightFix;
    public AudioClip lightSwitch;
    public AudioClip tapNHoldComplete;

    public AudioSource audioSource;
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    public void playAudioOneShot(AudioClip requiredAudioClip)
    {
        if (!audioSource.isPlaying)
        {
            Debug.Log("audioShot");
            audioSource.PlayOneShot(requiredAudioClip);
        }
    }

    public void stopAudio()
    {
        audioSource.Stop();
    }
}
