using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MCQEvaluate : MonoBehaviour
{

    public MCQObjectDB[] allMCQs = new MCQObjectDB[0];
    public Text numberOferror;


    public GameObject winningtext;
    public GameObject OnEvaluateObj;
    public GameObject losingtext;

    int totalNumberOfMCQ;
    int correctCount;

    public moveTagTo moveTagToObject;
    public void EvaluateMCQs()
    {
        totalNumberOfMCQ = allMCQs.Length;
        correctCount=0;
        foreach (var item in allMCQs)
        {
            if (item.selectedChoice == item.RightChoice)
            {
                correctCount++;
            }
        }

        winningtext.SetActive(false);
        losingtext.SetActive(false);
       


        Debug.Log(correctCount);

        if (correctCount== totalNumberOfMCQ)
        {
            Debug.Log("Winner");
            OnEvaluateObj.SetActive(true);
            winningtext.SetActive(true);

            moveTagToObject.assignParent();
        }
        else
        {
       //     errorCount();
       //     losingtext.SetActive(true);
        }


    }


    public void errorCount()
    {
       

        numberOferror.text = (totalNumberOfMCQ - correctCount).ToString();
    }
}
