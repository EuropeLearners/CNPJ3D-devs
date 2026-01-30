using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class PlayerJSONUpdate : MonoBehaviour
{
    public static PlayerJSONUpdate Instance;

    public void Awake()
    {
        //Making Singleton

        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }
    
    public string API_URL;

    private void Start()
    {

      
    }

    public void sendCoinData(int totalCoins)
    {
        StartCoroutine(sendCoinData_APIcall(totalCoins));
        Debug.Log("1");
    }

    public void sendStaminaData(float stamina)
    {
        StartCoroutine(sendStaminaData_APIcall((int)stamina));
    }

    public void LevelProgress(string CurrentBlock, int stageCleared)
    {
        StartCoroutine(LevelProgress_APICall(CurrentBlock, stageCleared));
    }

    

    IEnumerator sendCoinData_APIcall(int totalCoins)
    {
      
        WWWForm form = new WWWForm();

        if (!Application.isEditor)
        {
            form.AddField("email", EntryData.userCentralData.email);
            form.AddField("coins", totalCoins);
        }
        

        if (Application.isEditor)
        {
            // Show editor GUI
            API_URL = "https://dev.bigmetacity.com" + API_URL;
            
            form.AddField("email", "contact@twinreality.in");
            form.AddField("coins", totalCoins);
            
        }
        Debug.Log("2");





        UnityWebRequest www = UnityWebRequest.Post(API_URL, form);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(www.error);
        }
        else
        {
            Debug.Log("Form upload complete!");
            Debug.Log("3    ");
        }
    }

    IEnumerator sendStaminaData_APIcall(int stamina)
    {


        WWWForm form = new WWWForm();

        if (EntryData.userCentralData != null )
        {
            form.AddField("email", EntryData.userCentralData.email);
            form.AddField("stamina", stamina);

        }

        UnityWebRequest www = UnityWebRequest.Post(API_URL, form);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(www.error);
        }
        else
        {
            Debug.Log("Form upload complete!");

        }
    }

    IEnumerator LevelProgress_APICall(string CurrentBlock, int completedStage)
    {
        WWWForm form = new WWWForm();
        form.AddField("email", EntryData.userCentralData.email);
        form.AddField(CurrentBlock, completedStage);

        UnityWebRequest www = UnityWebRequest.Post(API_URL, form);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(www.error);
        }
        else
        {
            Debug.Log("Form upload complete!");

        }
    }

}
