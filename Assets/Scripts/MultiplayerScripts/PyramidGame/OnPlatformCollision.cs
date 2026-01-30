using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class OnPlatformCollision : MonoBehaviour
{
    public bool isPlayerOnPlane;
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            isPlayerOnPlane = true;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isPlayerOnPlane = true;
        }
    }

    private void OnTriggerExit(Collider collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            isPlayerOnPlane = false;
        }
    }
    //Function used to reset the Collision Booleans
    public void resetPlayerCollisionBool()
    {
        isPlayerOnPlane = false;
    }
}