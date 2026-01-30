using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class MCQObjectDB : MonoBehaviour
{

   

    public string hint;
    public string option_1;
    public string option_2;
    public string option_3;

    public int selectedChoice;
    public int RightChoice;

    bool inProximity;

    public UnityEvent onTriggerStay;
    public UnityEvent onTriggerExit;

    public Button actionButton;


    public GameObject boundry;
    public GameObject newModel;
    

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            inProximity = true;
            onTriggerStay.Invoke();

            actionButton.onClick.AddListener(sendData);
        }

        if (Input.GetKey(KeyCode.E))
        {
            sendData();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            inProximity = false;
            onTriggerExit.Invoke();
        }
    }

    public void sendData()
    {
        MCQCardInfo.Instance.hint = hint;
        MCQCardInfo.Instance.option_1 = option_1;
        MCQCardInfo.Instance.option_2 = option_2;
        MCQCardInfo.Instance.option_3 = option_3;

        MCQCardInfo.Instance.fillData();
        MCQCardInfo.Instance.currentMCQObj = this.gameObject.GetComponent<MCQObjectDB>();



    }

    public GameObject redTag;
    public GameObject AnotherAreaTag;
    public GameObject TrashTag;

    public GameObject onSelectedWrong;
    public GameObject MCQ_Canvas;
    public GameObject eToActionButton;

    public void enterSelectedChoice(int choice)
    {
        selectedChoice = choice;


        if (selectedChoice != RightChoice)
        {
            onSelectedWrong.SetActive(true);
        }
        else
        {


            redTag.SetActive(false);
            AnotherAreaTag.SetActive(false);
            TrashTag.SetActive(false);


            if (choice == 1)
            {
                redTag.SetActive(true);
            }
            if (choice == 2)
            {
                AnotherAreaTag.SetActive(true);
            }
            if (choice == 3)
            {
                TrashTag.SetActive(true);
            }

            MCQ_Canvas.SetActive(false);

            if (this.gameObject.GetComponent<BoxCollider>() != null)
            {
                this.gameObject.GetComponent<BoxCollider>().enabled = false;
            }
            eToActionButton.SetActive(false);



        }
    }


}
