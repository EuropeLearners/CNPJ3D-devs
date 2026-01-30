using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class InitialBlockData : MonoBehaviour
{
    public ImageBatchLoaderDemo imageLoader;
    public MarksAssets.VideoPlayerWebGL.VideoPlayerWebGL videoBanner;

    public string API_URL;


    private void Start()
    {
        StartCoroutine(GetBlockData());
    }

    Root blockJson;

    IEnumerator GetBlockData()
    {
        WWWForm form = new WWWForm();

#if UNITY_EDITOR
        if (Application.isEditor)
        {
            // Show editor GUI
            API_URL = "https://www.bigmetacity.com" + API_URL;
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
            blockJson= JsonUtility.FromJson<Root>(www.downloadHandler.text);

            // Sending Images links to image laoder

            imageLoader.m_ImageUrls[0] = blockJson.data.bannerUrl;
            imageLoader.m_ImageUrls[1] = blockJson.data.logoUrl;

            imageLoader.LoadImagesByUrl();

            Debug.Log(blockJson.data.videoUrl);
            videoBanner.URL = blockJson.data.videoUrl;

            Debug.Log(blockJson.data.videoUrl);


            videoBanner.gameObject.SetActive(true);
           // imageLoader.m_ImageUrls[2] = blockJson.data.bannerUrl;

        }
    }


}


[Serializable]
// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
public class Data
{
    public int block ;
    public string logoUrl ;
    public string bannerUrl ;
    public string videoUrl;

}

[Serializable]
public class Root
{
    public bool error ;
    public Data data ;
}


