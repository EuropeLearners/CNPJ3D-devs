using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;


public class showValue : MonoBehaviour
{
    public Slider slider;
    public TMP_Text text;

    public RectTransform handleRect;

    public UnityEvent onComplete;

    bool callOnce;
    private void Update()
    {
        text.text = slider.value.ToString();
        if (slider.value > 0.989)
        {
            if (callOnce == false)
            {
                callOnce = true;
                onComplete.Invoke();
            }
        }
    }

    public Vector3 targetPosition = Vector3.zero;      // x,y,z = 0
    public float targetWidth = 20f;
    public float targetHeight = 0f;

    public void handleRectFix()
    {
        Invoke("handleRectFixwithDelay",0.2f);        
    }

    void handleRectFixwithDelay()
    {
      // Debug.Log("aaaa");
        handleRect.anchoredPosition = targetPosition;
        handleRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, targetWidth);
        handleRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, targetHeight);

    }
}
