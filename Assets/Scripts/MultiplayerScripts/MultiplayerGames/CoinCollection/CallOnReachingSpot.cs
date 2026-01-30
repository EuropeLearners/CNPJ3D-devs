using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CallOnReachingSpot : MonoBehaviour
{

    public UnityEvent onReachingSpot;
    public UnityEvent onLeavingSpot;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag=="Player")
        {
            onReachingSpot.Invoke();
        }
    }

   
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            onLeavingSpot.Invoke();
        }
    }
}
