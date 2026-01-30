using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class TapAndHoldMechanism : MonoBehaviour, IPointerUpHandler, IPointerDownHandler
{
    public Text displayText;
    private float currentValue = 0;
    private float currentValueTemp = 0;
    private Coroutine currentCoroutine = null;


    void Update()
    {
        // Update the display text with the current value
       
        {
            if (currentValueTemp != currentValue)
            {
                currentValueTemp = currentValue;
                Debug.Log(currentValue.ToString("F0"));
            }
        }

        if (currentValue == 100)
        {
            this.gameObject.SetActive(false);
        }

    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Start incrementing when the button is pressed
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }
        currentCoroutine = StartCoroutine(IncrementCoroutine());
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Start decrementing when the button is released
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }
        currentCoroutine = StartCoroutine(DecrementCoroutine());
    }

    IEnumerator IncrementCoroutine()
    {
        float duration = 2.5f;
        float startValue = currentValue;
        float endValue = 100;
        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            currentValue = Mathf.Lerp(startValue, endValue, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        currentValue = endValue;
    }

    IEnumerator DecrementCoroutine()
    {
        float duration = 0.25f;
        float startValue = currentValue;
        float endValue = 0;
        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            currentValue = Mathf.Lerp(startValue, endValue, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        currentValue = endValue;
    }
}
