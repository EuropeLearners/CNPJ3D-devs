using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Task2Script : MonoBehaviour
{
    public GameObject CallPanel;
    public GameObject CoinCollectionInstructionsPanel;

    public UnityEvent OnEnable;
    public UnityEvent OnTaskCoinsCollected;
    private int CoinCounter;
    private bool hasinvoked = false;

    void Start()
    {

        AudioManagerToJS.Instance.AudioToJS("It_going_to_be.mp3");

        OnEnable.Invoke();
        StartCoroutine(CallPanelTimer());


    }

    IEnumerator CallPanelTimer()
    {
        yield return new WaitForSeconds(5);
        CallPanel.SetActive(false);
        CoinCollectionInstructionsPanel.SetActive(true);
    }

    private void Update()
    {
        CoinCounter = CoinTracker.Instance.counter;

        if (CoinCounter == 10 && !hasinvoked)
        {
            OnTaskCoinsCollected.Invoke();
            hasinvoked = true;
        }
    }
}
