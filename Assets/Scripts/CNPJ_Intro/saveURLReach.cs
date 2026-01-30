using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using Vuplex.WebView;
public class saveURLReach : MonoBehaviour
{
    private void Update()
    {
       // PlayerPrefs.DeleteAll();
        if (Input.GetKey(KeyCode.L))
        {
            saveCompeltionStep2();
        }
    }

    public void saveCompeltionStep2()
    {
        PlayerPrefs.SetInt("completedLevel2", 1);
    }

    public UnityEvent completedStep2;

    private void Start()
    {
        if (PlayerPrefs.GetInt("completedLevel2") == 1)
        {
            completedStep2.Invoke();
        }
        else
        {

        }
    }
}
