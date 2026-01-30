using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class IntroOutroZeroWaste : MonoBehaviour
{
    public UnityEvent onStart;
    public UnityEvent onComplete;


    // Start is called before the first frame update
    void Start()
    {
        onStart.Invoke();
    }

    public void onGameComplete()
    {
       /* PlayerJSONUpdate.Instance.LevelProgress("block1", 4);
        LevelProgressBar.Instance.CheckLevelProgress(4);
        LevelProgressBar.Instance.ProgressInitializer();
       */
        Invoke("onGameCompleteWithDelay", 3);
    }

    private void onGameCompleteWithDelay()
    {
        onComplete.Invoke();
    }
}
