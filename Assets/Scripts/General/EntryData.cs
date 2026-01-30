using System.Collections;
using System;
using UnityEngine.SceneManagement;
using UnityEngine;
using com.ootii.Cameras;
using UnityEngine.Networking;
using UnityEngine.Events;

public class EntryData : MonoBehaviour
{


    public static BaseDataClass userCentralData;
    public string API_URL;

    public static initialPlayerData initialPlayerData_Obj;

    public static bool isPreviewMode;

    public bool noPreviousCoin;

    private void Start()
    {
       StartCoroutine(GetPlayerData_APICall());        
       InvokeRepeating("SavePlayerPoition", 3, 1);
    }
        
    public void processData(string userJSON)
    {
        
        userCentralData = JsonUtility.FromJson<BaseDataClass>(userJSON);

        Debug.Log("AvatarURL_EntryData" + EntryData.userCentralData.avatarUrl);

        Debug.Log(userCentralData.email);
        Debug.Log(userCentralData.CNPJ_ID);
        CNPJ3DApiManager.Instance.setUID(userCentralData.CNPJ_ID,
            int.Parse(userCentralData.idEquipe), 
            int.Parse(userCentralData.idSala));


    }


    public static bool inGame;



    public void SavePlayerPoition()
    {

        Vector3 _playerPosition = CameraController.Instance.Anchor.gameObject.transform.position;

        if (_playerPosition != null && !inGame)
        {
            PlayerPrefs.SetString(SceneManager.GetActiveScene().name.ToString(), JsonUtility.ToJson(_playerPosition));

        }
    }


    public void ControlInBool(bool isTrue)
    {
        inGame = isTrue;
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
            initialPlayerData_Obj = JsonUtility.FromJson<initialPlayerData>(www.downloadHandler.text);

            if (noPreviousCoin)
            {
                CoinTracker.Instance.counter = 0;

            }
            else
            {
                CoinTracker.Instance.counter = (int)initialPlayerData_Obj.data.coins;
            }
            HealthBarScript.Instance.health = initialPlayerData_Obj.data.stamina;
            //   LevelProgressBar.Instance.CheckLevelProgress(initialPlayerData.data.block1);

        }
       // Debug.Log("6");
    }

    public void previewMode()
    {
        Debug.Log("previewMode_Activated");
        isPreviewMode = true;
    }

}

[Serializable]
public class BaseDataClass
{
    public string name;
    public string email;
    public string avatarUrl;
    public string CNPJ_ID;
    public string idEquipe;
    public string idSala;
}

[Serializable]
// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
public class initialPlayerData_All
{
    public string name;
    public string email;
    public string avatarUrl;
    public int stamina;
    public int coins;
    public int block1;

}

[Serializable]
public class initialPlayerData
{
    public bool error;
    public initialPlayerData_All data;
}

