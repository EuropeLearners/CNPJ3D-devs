using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;


public class carryObjectforSetInOrder : MonoBehaviour
{


    public float initialScale;
    public float miniScale;

    public Button interactButton;


    public UnityEvent onTriggerStay;
    public UnityEvent onTriggerExit;
    bool inProximity;

    bool callOnce;
    private void OnTriggerStay(Collider other)
    {
        if (!setInOrderManger.Instance.isCarrying && other.gameObject.tag == "Player")
        {

            interactButton.onClick.AddListener(CarryObject);

            if (Input.GetKey(KeyCode.E))
            {
                CarryObject();



            }
            if (!callOnce)
            {
                onTriggerStay.Invoke();
                callOnce = true;
            }
        }
    }



    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {          
            onTriggerExit.Invoke();
            callOnce = false;
        }
    }

    public GameObject parallelObject;

    public string area;

    public void CarryObject()
    {
        setInOrderManger.Instance.CarryObject(this.gameObject,parallelObject,area);

        //disable collider on picking
        if (this.GetComponent<BoxCollider>() != null)
        {
            this.GetComponent<BoxCollider>().enabled = false;
        }

        onTriggerExit.Invoke();
    }

}
