using UnityEngine;
using UnityEngine.Networking;
using System.Collections.Generic;
using System.Collections;

public class FetchQuestions : MonoBehaviour
{
    public string url ;
    public QuizData quizData;

    public UpdatedPlatformChecker _UpdatedPlatformChecker;

    void Start()
    {
        url = _UpdatedPlatformChecker.quizURL;
        StartCoroutine(FetchQuestionData(url));
               
    }
    IEnumerator FetchQuestionData(string apiUrl)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(apiUrl))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error fetching data: " + webRequest.error);

                StartCoroutine(FetchQuestionData(url));               
            }
            else
            {
                Debug.Log("quiz1");
               
                string jsonData = webRequest.downloadHandler.text;
                quizData = JsonUtility.FromJson<QuizData>(jsonData);
            }
        }
    }
}

[System.Serializable]
public class Quiz
{
    public string Q;
    public string A;
    public string B;
    public string C;
    public string D;
    public string answerKey;
}

[System.Serializable]
public class Topic
{
    public string name;
    public bool active;
    public Quiz[] quizzes;
}

[System.Serializable]
public class QuizData
{
    public int total;
    public Topic[] documents;
}
