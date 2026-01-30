using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveURLandOpenInMeetingroom : MonoBehaviour
{
   
    public void saveURL(string URL)
    {
        Debug.Log(URL);

        //  PlayerPrefs.SetString("currentCoursePath", Application.absoluteURL.ToString());
        PlayerPrefs.SetString("currentCoursePath", URL);

    }

    public void OpenWebPage()
    {

        Debug.Log(PlayerPrefs.GetString("currentCoursePath"));

        Application.ExternalEval("window.open('" + PlayerPrefs.GetString("currentCoursePath") + "','_self')");
        
     

    }
}
