using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class CurrentTaskInstructor : MonoBehaviour
{
    public Text instructorText;


    public UnityEvent OnEnable;

    public void Start()
    {
        OnEnable.Invoke();
        //GlowAnim.SetTrigger("CurrentInstructionsHighlighter");
    }

    public void populateText(string currentTask)
    {
        OnEnable.Invoke();
     //   Debug.Log(currentTask);
        instructorText.text = currentTask;
    }
}
