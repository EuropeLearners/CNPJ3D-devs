using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CallPanelOpner : MonoBehaviour
{
    public GameObject CallPanel;
    public Button EndCall;

   

    // Start is called before the first frame update
    void Start()
    {

        StartCoroutine(callPanelOpner());  
    }

    public void playAudio()
    {
        AudioManagerToJS.Instance.AudioToJS("You_are_late.mp3");

    }



    IEnumerator callPanelOpner()
    {
        yield return new WaitForSeconds(3);
        CallPanel.SetActive(true);
    }

    public void ReCallPanelOpner()
    {
        StartCoroutine(callPanelOpner());
    }

    IEnumerator callPanelCloser()
    {
        yield return new WaitForSeconds(8);
        EndCall.onClick.Invoke();
    }

    public void CallPanelCloser()
    {
        StartCoroutine(callPanelCloser());
    }
}
