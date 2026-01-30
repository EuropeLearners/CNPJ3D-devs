using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using TMPro;
using com.ootii.Cameras;

public class ScreenControl_DiscussionTopic : MonoBehaviourPun
{

    public GameObject topicSceen;
    public GameObject topicSceen_control;

    public TMP_Text questionText; // Assign this from the inspector
    private int currentQuestionIndex = 0;
    private string[] questions = new string[]
    {
        "What did we achieve \n in this experience?",
        "how is the improved environment \n better for the workers now?",
        "What did you learn from \n the experience?",
        "what did you think \n was the most useful step?",
        "How can we apply this \n to our workplace?",
        "Where would we start?",
        "How do we get started?",
        "What are our next steps?",
    };

    public Button previousButton; 
    public Button nextButton;
    public Button completedButton;

    public GameObject discussionPanelNotify;
    public GameObject experinceCompleted;
    

    public void initiateTopicDiscussion()
    {
        discussionPanelNotify.SetActive(true);
        if ((string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Leader")
        {
            topicSceen.SetActive(true);
            topicSceen_control.SetActive(true);
        }
        else
        {
            topicSceen.SetActive(true);
        }
    }




    public void nextButton_pun()
    {
        photonView.RPC("changeTopicOnScreenPUN", RpcTarget.All,true);
    }

    public void previousButton_pun()
    {
        photonView.RPC("changeTopicOnScreenPUN", RpcTarget.All,false);
    }
    public void OnCompletedButton_pun()
    {
        photonView.RPC("OnCompletedButton", RpcTarget.All);
    }


    [PunRPC]
    public void changeTopicOnScreenPUN(bool next)
    {
        
        if (next)
        {
            if (currentQuestionIndex < questions.Length - 1)
            {
                currentQuestionIndex++;
                UpdateQuestion();
            }
        }
        else
        {
            if (currentQuestionIndex > 0)
            {
                currentQuestionIndex--;
                UpdateQuestion();
            }
        }

        
    }


    [PunRPC]
    public void OnCompletedButton()
    {
        experinceCompleted.SetActive(true);
    }
    private void UpdateQuestion()
    {
        questionText.text = questions[currentQuestionIndex];
        previousButton.interactable = currentQuestionIndex > 0;
        nextButton.interactable = currentQuestionIndex < questions.Length - 1;
        if (!nextButton.interactable)
        {
            completedButton.interactable = true;
        }
        else
        {
            completedButton.interactable = false;

        }
    }
}
