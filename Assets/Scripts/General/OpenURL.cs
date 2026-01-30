using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class OpenURL : MonoBehaviour
{
    public bool onSamePage;
    public float delay;
    public string URL_IfNeeded;

    public void OpenWebPage(string URL)
    {
        if (onSamePage)
        {
            Application.ExternalEval("window.open('" + URL + "','_self')");
        }
        else
        {
            Application.ExternalEval("window.open('" + URL + "')");
        }

    }

    public void RefreshSamePage()
    {
        Application.ExternalEval("window.open('" + Application.absoluteURL + "','_self')");
    }

    public void callPageWithDelay()
    {
        Invoke("callURL", delay);
       // StartCoroutine(callPageWithDelayCroutine(URL));
    }
    
    IEnumerator callPageWithDelayCroutine(string URL)
    {
        yield return new WaitForSeconds(delay);
        OpenWebPage(URL);
        
    }

    public void callURL()
    {
        OpenWebPage(URL_IfNeeded);
    }

   

}
