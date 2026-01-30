using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class disableIframe : MonoBehaviour
{
    public GameObject CanvasIframe;

    public UnityEvent iframeDisabled;

    public void disableIframeObject()
    {
        CanvasIframe.gameObject.SetActive(false);
        iframeDisabled.Invoke();
    }
}
