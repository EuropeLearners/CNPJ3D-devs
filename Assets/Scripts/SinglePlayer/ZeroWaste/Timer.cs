using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class Timer : MonoBehaviour
{
    public static float initialProvidedTime;
    public float timeRemaining;
    public Text timeText;
    public string Texttodisplay;

    public UnityEvent OnTimerFinished;
    public UnityEvent OnTenSecondsLeft;

    private float timetoExecuteEvent = 10;


    private void Start()
    {
       

        initialProvidedTime = timeRemaining;
    }

    public void resetTimer()
    {
        timeRemaining = initialProvidedTime;
    }


    private void Update()
    {
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            string timeString = string.Format("{0:00}:{1:00}", minutes, seconds);
            timeText.text = Texttodisplay + timeString;
            if(timeRemaining < timetoExecuteEvent)
            {
                Debug.Log("Excetuted");
                OnTenSecondsLeft.Invoke();
            }
        }
        else if (timeRemaining < 0)
        {
            timeText.text = Texttodisplay + "00:00";
            OnTimerFinished.Invoke();
        }
        else
        {
            // Time is up
            timeRemaining = 0f;
            OnTimerFinished.Invoke();
        }
    }
}
