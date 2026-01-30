using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MCQCardInfo : MonoBehaviour
{
    public static MCQCardInfo Instance;

    public void Awake()
    {
        //Making Singleton

        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }


    public string hint;

    public string option_1;
    public string option_2;
    public string option_3;



    public Text hint_text;
    public Text option_1_text;
    public Text option_2_text;
    public Text option_3_text;

    public GameObject MCQ_Canvas;


    public MCQObjectDB currentMCQObj;

   public void fillData()
    {
        hint_text.text = hint;
        option_1_text.text = option_1;
        option_2_text.text = option_2;
        option_3_text.text = option_3;

        MCQ_Canvas.SetActive(true);
    }

    public void OnChoosingAnswer(int givenAnswer)
    {
        currentMCQObj.enterSelectedChoice(givenAnswer);

        if (GetComponent<MCQEvaluate>()!=null)
        {
            GetComponent<MCQEvaluate>().EvaluateMCQs();
            Debug.Log("sd");
        }
    }


}
