using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using Photon.Pun;
using com.ootii.Cameras;
//using ReadyPlayerMe.AvatarLoader;

public class Pyramid_Manager : MonoBehaviour
{
    public GameObject timerTextParent;
    public GameObject scoreboardParent;
    
    public TMP_Text timeText;

    public UpdatedPlatformChecker platformChecker;

    public float timeRemaining;
    
    private bool activatetimer;

    public UnityEvent startGameCall;


    bool alreadyGoneThroughInto;

    //Used to Start the Timer when the Player clicks the Ready Button
    public void StartGame()
    {
      //  CloseIntoOrFinishedIntro();

      

        if (!alreadyGoneThroughInto)
        {
            AudioManagerToJS.Instance.PausAudioToJS();
            AudioManagerToJS.Instance.AudioToJS("PyramidRaceIntro.mp3");
            startGameCall.Invoke();

            alreadyGoneThroughInto = true;
        }
        else
        {
            CloseIntoOrFinishedIntro();
        }
    }

    public void CloseIntoOrFinishedIntro()
    {
        timerTextParent.SetActive(true);
        activatetimer = true;
        timeRemaining = 7;
    }

    bool callOnce = false;

    private void Update()
    {
        //Timer
        if (timeRemaining > 0)
        {
            if (!callOnce && timeRemaining < 5)
            {
                callOnce = true;
                
                AudioManagerToJS.Instance.PausAudioToJS();
                AudioManagerToJS.Instance.AudioToJS("InitialCountDownTimer.mp3");
            }

            timeRemaining -= Time.deltaTime;
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            string timeString = string.Format("{0:00}", seconds);

            timeText.text = timeString;
        }
        else if (timeRemaining < 0)
        {
           
            timeText.text = "00";
            timeRemaining = 0;
        }

        // Actions to perform after the timer completes in each conditions
        if(timeRemaining < 0 && activatetimer)
        {
            activatetimer = false;
            StartCoroutine(MovePlayer());
            platformChecker.StartGame();
            timerTextParent.SetActive(false);
            callOnce = false; ;
        }
    }

    IEnumerator MovePlayer()
    {
        yield return new WaitForSeconds(0.5f);
        scoreboardParent.SetActive(true);
    }
}
