using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class OnTriggerEnterExitPlayer : MonoBehaviour
{

    public UnityEvent onTriggerEnter_Event;
    public UnityEvent onTriggerExit_Event;

    public string tagName;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == tagName)
        {
            onTriggerEnter_Event.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("Left");
        if (other.tag == tagName)
        {
            onTriggerExit_Event.Invoke();
        }
    }

}
