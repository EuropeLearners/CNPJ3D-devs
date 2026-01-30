using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StagesInProgress : MonoBehaviour
{
    public Button actionButton;
    public TMP_Text stageName;
    public Image indicator;
    public int stageNumber;

     public void changeStage()
     {
        CourseStepManager.Instance.currentStep = stageNumber;
        CourseStepManager.Instance.jumpToModule();

       // Debug.Log("StageNuber  " + stageNumber);
     }

}
