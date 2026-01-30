using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Events;

public class StageManager : MonoBehaviour
{
    public string API_URL;

    public static Root initialPlayerData;
    

    private void Start()
    {
        StartCoroutine(GetPlayerData_APICall());
    }

   

    IEnumerator GetPlayerData_APICall()
    {

        yield return new WaitForSeconds(1f);

        WWWForm form = new WWWForm();

#if UNITY_EDITOR
        if (Application.isEditor)
        {
            // Show editor GUI
            API_URL = "https://dev.bigmetacity.com" + API_URL;
        }
#endif




#if UNITY_EDITOR
        if (Application.isEditor)
        {
            // Show editor GUI
            form.AddField("email", "contact@twinreality.in");


        }
#endif

#if UNITY_WEBGL
        if (!Application.isEditor)
        {
            form.AddField("email", EntryData.userCentralData.email);

        }
#endif 

        
        
        UnityWebRequest www = UnityWebRequest.Post(API_URL, form);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(www.error);
           
        }
        else
        {
            initialPlayerData = JsonUtility.FromJson<Root>(www.downloadHandler.text);
          
            AllocateStage();

            CoinTracker.Instance.counter = (int)initialPlayerData.data.coins;
            HealthBarScript.Instance.health = initialPlayerData.data.stamina;
         //   LevelProgressBar.Instance.CheckLevelProgress(initialPlayerData.data.block1);

        }
        Debug.Log("6");
    }



    public UnityEvent closeAllStage;
    public UnityEvent initialStage;
    public UnityEvent stage1Cleared;
    public UnityEvent stage2Cleared;
    public UnityEvent stage3Cleared;
    public UnityEvent stage4Cleared;
    public UnityEvent stage5Cleared;

    public void AllocateStage()
    {
        if (initialPlayerData.data.block1 == 0)
        {
            initialStage.Invoke();
        }

        if (initialPlayerData.data.block1==1)
        {
            stage1Cleared.Invoke();
        }
        if (initialPlayerData.data.block1 == 2)
        {
            stage2Cleared.Invoke();
        }

        if (initialPlayerData.data.block1 == 3)
        {
            stage3Cleared.Invoke();
        }

        if (initialPlayerData.data.block1 == 4)
        {
            stage4Cleared.Invoke();
        }
    }












    [Serializable]
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Data
    {
        public string name;
        public string email;
        public string avatarUrl;
        public int stamina;
        public int coins;
        public int block1;

    }

    [Serializable]
    public class Root
    {
        public bool error;
        public Data data;
    }

}




