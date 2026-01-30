using com.ootii.Utilities.Debug;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
//using Mono.Cecil.Cil;

public class PlatformFloater : MonoBehaviour
{
    public TMP_Text questionTextComponent;
    public Transform[] CurrentPlatforms;
    public GameObject[] NextQuestionPlatfroms;
    private GameObject correctOptionPlatform;
    public GameObject PlatfromA;
    public GameObject PlatfromB;
    public GameObject PlatfromC;
    public GameObject PlatfromD;
    public GameObject FloatingPlane;

    private Vector3 CorrectPlatfromPosition;

    public float moveSpeed = 1.5f;
    public float timetoMove = 2.0f;

    private bool isOptionChecked;
    private bool activatetimer = true;

    private FetchQuestions fetchQuestions;
    private QuizData quizData;

    private Quiz[] activeQuestionsArray;

    public int currentQuestionIndex = 0;
    public string correctAnswer;

    List<Quiz> activeQuestions = new List<Quiz>();

    //For Timer
    public static float initialProvidedTime;
    public float timeRemaining;
    public TMP_Text timeText;
    public string Texttodisplay;

    private void Start()
    {
        fetchQuestions = FindObjectOfType<FetchQuestions>();

        Invoke("FetchQuestions", 1);
        initialProvidedTime = timeRemaining;

        foreach (GameObject gameObject in NextQuestionPlatfroms)
        {
            gameObject.GetComponent<Collider>().enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(isOptionChecked)
        {
            //Moving only the correct platform
            correctOptionPlatform.transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);
        }

        if (timeRemaining > 0 && activatetimer)
        {
            timeRemaining -= Time.deltaTime;
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            string timeString = string.Format("{0:00}", seconds);

            timeText.text = Texttodisplay + timeString;
        }
        else if (timeRemaining < 0)
        {
            timeText.text = Texttodisplay + "00";
            activatetimer = false;
            CheckAnswer();
            timeRemaining = initialProvidedTime;
        }
    }

    //Function to Check Answer
    public void CheckAnswer()
    {

        FloatingPlane.GetComponent<Collider>().enabled = false;

        CheckCorrectPlatform();
        CorrectPlatfromPosition = correctOptionPlatform.transform.position;
        StartCoroutine(EnableColliders());
    }

    void FetchQuestions()
    {
        if (fetchQuestions != null)
        {
            quizData = fetchQuestions.quizData;
            activeQuestions.Clear();

            foreach (Topic topic in quizData.documents)
            {
                if (topic.active)
                {
                    //For Finding the No. of questions in each topic
                    Debug.Log("Active Topic Name : " + topic.name + ", Number of Questions : " + topic.quizzes.Length);

                    //Making the Array of Ative Questions
                    foreach (Quiz quiz in topic.quizzes)
                    {
                        activeQuestions.Add(quiz);
                        activeQuestionsArray = activeQuestions.ToArray();
                    }
                }
                else if(!topic.active)
                {
                    //For Finding the No. of questions in each topic
                    Debug.Log("Not Active Topic Name : " + topic.name + ", Number of Questions : " + topic.quizzes.Length);
                }
            }
        }
        else
        {
            Debug.LogError("FetchQuestions script not found in the scene.");
        }

        ShowCurrentQuestion();
    }

    //Function to Show the Current Question in the Game
    void ShowCurrentQuestion()
    {
        if (currentQuestionIndex < activeQuestionsArray.Length)
        {
            questionTextComponent.text = activeQuestionsArray[currentQuestionIndex].Q;
            correctAnswer = activeQuestionsArray[currentQuestionIndex].answerKey;

            // Access the child objects (each holding a text component)
            for (int i = 0; i < questionTextComponent.transform.childCount; i++)
            {
                Transform optionContainer = questionTextComponent.transform.GetChild(i);

                // Ensure the child object has a text component
                TMP_Text optionText = optionContainer.GetComponentInChildren<TMP_Text>();
                if (optionText != null)
                {
                    switch (i)
                    {
                        case 0:
                            optionText.text = "A: " + activeQuestionsArray[currentQuestionIndex].A;
                            break;
                        case 1:
                            optionText.text = "B: " + activeQuestionsArray[currentQuestionIndex].B;
                            break;
                        case 2:
                            optionText.text = "C: " + activeQuestionsArray[currentQuestionIndex].C;
                            break;
                        case 3:
                            optionText.text = "D: " + activeQuestionsArray[currentQuestionIndex].D;
                            break;
                        default:
                            break;
                    }
                }
            }
        }
    }

    //Function that check for the Correct Answer and Inactivates other Platforms
    void CheckCorrectPlatform()
    {
        if (correctAnswer == "A")
        {
            PlatfromB.SetActive(false);
            PlatfromC.SetActive(false);
            PlatfromD.SetActive(false);
            correctOptionPlatform = PlatfromA;
            isOptionChecked = true;
        }
        else if (correctAnswer == "B")
        {
            PlatfromA.SetActive(false);
            PlatfromC.SetActive(false);
            PlatfromD.SetActive(false);
            correctOptionPlatform = PlatfromB;
            isOptionChecked = true;
        }
        else if (correctAnswer == "C")
        {
            PlatfromA.SetActive(false);
            PlatfromB.SetActive(false);
            PlatfromD.SetActive(false);
            correctOptionPlatform = PlatfromC;
            isOptionChecked = true;
        }
        else if (correctAnswer == "D")
        {
            PlatfromA.SetActive(false);
            PlatfromB.SetActive(false);
            PlatfromC.SetActive(false);
            correctOptionPlatform = PlatfromD;
            isOptionChecked = true;
        }
    }

    void ShufflePositions()
    {
        Vector3[] initialPositions = new Vector3[CurrentPlatforms.Length];

        // Store the initial positions of the cubes
        for (int i = 0; i < CurrentPlatforms.Length; i++)
        {
            initialPositions[i] = CurrentPlatforms[i].position;
        }

        // Shuffle the array of initial positions
        for (int i = 0; i < initialPositions.Length; i++)
        {
            Vector3 temp = initialPositions[i];
            int randomIndex = Random.Range(i, initialPositions.Length);
            initialPositions[i] = initialPositions[randomIndex];
            initialPositions[randomIndex] = temp;
        }

        // Assign shuffled positions to the cubes
        for (int i = 0; i < CurrentPlatforms.Length; i++)
        {
            CurrentPlatforms[i].position = initialPositions[i];
        }
    }

    void ShowNextQuestion()
    {
        resetPlatform();
        currentQuestionIndex++;
        ShowCurrentQuestion();
    }

    void resetPlatform()
    {
        PlatfromA.SetActive(true);
        PlatfromB.SetActive(true);
        PlatfromC.SetActive(true);
        PlatfromD.SetActive(true);
        ShowCurrentQuestion();
        ShufflePositions();
    }

    System.Collections.IEnumerator EnableColliders()
    {
        yield return new WaitForSeconds(timetoMove);

        isOptionChecked = false;
        correctOptionPlatform.SetActive(false);
        correctOptionPlatform.transform.position = CorrectPlatfromPosition;

        FloatingPlane.GetComponent<Collider>().enabled = true;

        foreach (GameObject gameObject in NextQuestionPlatfroms)
        {
            gameObject.GetComponent<Collider>().enabled = true;
        }

        //resetPlatform();
        ShowNextQuestion();
        activatetimer = true;
    }
}