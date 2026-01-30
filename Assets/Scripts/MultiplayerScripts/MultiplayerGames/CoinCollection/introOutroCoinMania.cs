using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public class introOutroCoinMania : MonoBehaviour
{
    public CurrentTaskInstructor currentTaskInstructor;

    public UnityEvent onStart;
    public UnityEvent onComplete;

   

    private void Start()
    {
        onStart.Invoke();
    }

    public void completePlaying()
    {

      /*  PlayerJSONUpdate.Instance.LevelProgress("block1", 2);
        LevelProgressBar.Instance.CheckLevelProgress(2);
        LevelProgressBar.Instance.ProgressInitializer();
      */
        Invoke("CallOnDelay_completePlaying", 3);
    }

    public void CallOnDelay_completePlaying()
    {
        onComplete.Invoke();
    }



  
}
