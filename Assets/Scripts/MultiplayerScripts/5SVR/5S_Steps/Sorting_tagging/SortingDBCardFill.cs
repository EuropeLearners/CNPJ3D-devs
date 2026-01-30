using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SortingDBCardFill : MonoBehaviour
{

    public static SortingDBCardFill Instance;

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



    public TMP_Text hint_text;
    public TMP_Text option_1_text;
    public TMP_Text option_2_text;
    public TMP_Text option_3_text;

    public GameObject MCQ_Canvas;


    public void fillData()
    {
        hint_text.text = hint;
       // option_1_text.text = option_1;
       // option_2_text.text = option_2;
       // option_3_text.text = option_3;

        MCQ_Canvas.SetActive(true);
    }

    public void enterSelectedChoice(int choice)
    {

        FiveS_Sorting.Instance.assignObjectSortingTags(choice);

        MCQ_Canvas.SetActive(false);
    }


}
