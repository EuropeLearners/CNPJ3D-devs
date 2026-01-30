using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices;

public class openIframe : MonoBehaviour
{

    [DllImport("__Internal")]
    private static extern void iframeOpen(string iframeURL);

    public string iframeURL;  
    // Start is called before the first frame update
    void Start()
    {
       // if (!Application.isEditor)
        {
            string iframeURL_Replaced = iframeURL.Replace("3301", CNPJ3DApiManager.Instance.idEquipe.ToString());
            Debug.Log(iframeURL_Replaced);
            iframeOpen(iframeURL_Replaced);
        }
    }

  
}
