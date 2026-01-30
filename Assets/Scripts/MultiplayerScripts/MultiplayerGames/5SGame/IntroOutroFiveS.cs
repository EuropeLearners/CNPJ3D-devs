using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class IntroOutroFiveS : MonoBehaviour
{
    public UnityEvent onStart;
    public UnityEvent onComplete;



    private void Start()
    {
        onStart.Invoke();
    }

    public void completePlaying()
    {

     /*   PlayerJSONUpdate.Instance.LevelProgress("block1", 3);
        LevelProgressBar.Instance.CheckLevelProgress(3);
        LevelProgressBar.Instance.ProgressInitializer();
     */
        Invoke("CallOnDelay_completePlaying", 3);
    }

    public void CallOnDelay_completePlaying()
    {
        onComplete.Invoke();
    }
}
