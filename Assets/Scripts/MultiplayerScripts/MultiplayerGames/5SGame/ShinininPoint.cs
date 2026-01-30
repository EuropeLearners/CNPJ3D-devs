using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;


public class ShinininPoint : MonoBehaviour
{
    public UnityEvent onAction;
    public UnityEvent onLeave;

    public GameObject onEtoAction;
    public Button actionButton;


    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player" )
        {
            onEtoAction.SetActive(true);
            actionButton.onClick.AddListener(invokeAction);

            if (Input.GetKey(KeyCode.E))
            {
                invokeAction();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            onLeave.Invoke();
        }
    }

    public void invokeAction()
    {
        onAction.Invoke();
    }
}
