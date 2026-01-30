using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DropAreaScript : MonoBehaviour
{
    public GameObject actionButton;
    public Button actionButton_Button;
    public string area;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player" && setInOrderManger.Instance.isCarrying)
        {
            actionButton.gameObject.SetActive(true);

            actionButton_Button.onClick.AddListener(OnDrop);

            if (Input.GetKey(KeyCode.E))
            {
                OnDrop();
            }

        }
       
    }

    private void OnTriggerExit(Collider other)
    {

        if (other.gameObject.tag == "Player")
        {
            actionButton.gameObject.SetActive(false);
        }
    }

    public void OnDrop()
    {
        setInOrderManger.Instance.DropObject(area);
        actionButton.gameObject.SetActive(false);
    }
}
