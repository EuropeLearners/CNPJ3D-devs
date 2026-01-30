using com.ootii.Utilities.Debug;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
//using Mono.Cecil.Cil;
using System.Runtime.CompilerServices;
using UnityEngine.Events;

public class UpdatedPlatformChecker : MonoBehaviour
{

    public string quizURL;

    public TMP_Text questionTextComponent;

    public GameObject TryAgainCanvas;
    public bool wrongAnswerSelected;

    public GameObject PlatfromA;
    public GameObject PlatfromB;
    public GameObject PlatfromC;
    public GameObject PlatfromD;

    public Transform[] PlatformTransforms;

    private GameObject correctOptionPlatform;
    private Vector3 CorrectPlatfromPosition;

    public OnPlatformCollision[] ColliderScripts;
    private bool isPlayerOnPlatformA;
    private bool isPlayerOnPlatformB;
    private bool isPlayerOnPlatformC;
    private bool isPlayerOnPlatformD;

    private bool activateTimer = false;
    public float timeToCheckAnswer = 1.0f;
    private float initialProvidedTime;
    public TMP_Text timeText;
    public float timeRemaining = 10;
    

    private FetchQuestions fetchQuestions;
    private QuizData quizData;
    private Quiz[] activeQuestionsArray;
    public int currentQuestionIndex = 0;
    public string correctAnswer;

    List<Quiz> activeQuestions = new List<Quiz>();

    public TMP_Text ScoreText;
    public int score;
    public Slider slider;
    private float lerpDuration = 2.0f;
    public Sprite CrownImage;
    private float lerpvalue;

    private float startFill;
    private float startTime;

    public bool QuestionsComplete;

    public Sprite DefaultScoreSprite;


    [Header ("For Score Slots Creation")]
    public GameObject objectToDuplicate;
    public GameObject parentObject;
    public int numberOfSlots = 10;
    public float distanceBetweenSlots = 2.0f;
    public float minY = 0f;
    public float maxY = 1325f;

    public UnityEvent ONGameComplete;
    public UnityEvent ONGameExit;

    public string currentTopic;

    public void GetQuizData(string URL)
    {
        quizURL = URL;
        Debug.Log("GetQuizData" + URL);
       
        //  StartCoroutine(FetchQuestionData(URL));
    }

    //Initial Function Used to Start fetching questions & Activate Timer
    public void StartGame()
    {


        fetchQuestions = FindObjectOfType<FetchQuestions>();
        currentQuestionIndex = 0;
        
        Invoke("FetchQuestions", 0);
        initialProvidedTime = timeRemaining;
        activateTimer = true;
    }

    bool callOnce=false;

    // Update is called once per frame
    void Update()
    {
        if (timeRemaining > 0 && activateTimer && !QuestionsComplete)
        {
            if (!callOnce && timeRemaining < 8.5f)
            {
                callOnce = true;
                callOnce2 = false;
                AudioManagerToJS.Instance.PausAudioToJS();
                AudioManagerToJS.Instance.AudioToJS("TimerWhenQuestionInProgress.mp3");
            }

            timeRemaining -= Time.deltaTime;
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            string timeString = string.Format("{0:00}", seconds);

            timeText.text = timeString;
        }
        else if (timeRemaining < 0)
        {
           
            timeText.text = "00";
            activateTimer = false;
            CheckAnswer();
            timeRemaining = initialProvidedTime;
            callOnce = false;
        }
    }

    //Function to Check Answer
    public void CheckAnswer()
    {
        CheckCorrectPlatform();
        CorrectPlatfromPosition = correctOptionPlatform.transform.position;
        StartCoroutine(ShowAnswer());
    }

   void FetchQuestions()
    {
        //Debug.Log("quiz2"+ fetchQuestions);
        if (fetchQuestions != null)
        {
            quizData = fetchQuestions.quizData;
            activeQuestions.Clear();

            foreach (Topic topic in quizData.documents)
            {
               // Debug.Log("quiz3"+ topic.name);
               // Debug.Log("quiz4"+ currentTopic);
                if (topic.name == currentTopic)
                {
                    //For Finding the No. of questions in each topic
                  //  Debug.Log("Active Topic Name : " + topic.name + ", Number of Questions : " + topic.quizzes.Length);

                    //Making the Array of Ative Questions
                    foreach (Quiz quiz in topic.quizzes)
                    {
                        activeQuestions.Add(quiz);
                        
                    }
                }
                else if (!topic.active)
                {
                    //For Finding the No. of questions in each topic
                   // Debug.Log("Not Active Topic Name : " + topic.name + ", Number of Questions : " + topic.quizzes.Length);
                }
            }

            int questionCount = activeQuestions.Count;
            int questionstoSelect = Mathf.Min(questionCount, 6);
            List<Quiz> selectedQuestions = new List<Quiz>();
            Debug.Log(questionCount);
            if (questionCount >= 6)
            {
                for (int i = 0; i < questionstoSelect; i++)
                {
                    int randomIndex = Random.Range(0, activeQuestions.Count);
                    selectedQuestions.Add(activeQuestions[randomIndex]);
                    activeQuestions.RemoveAt(randomIndex);
                }
            }
            else if (questionCount > 0 && questionCount < 6)
            {
                for (int i = 0; i < activeQuestions.Count; i++)
                {
                    int randomIndex = Random.Range(i, activeQuestions.Count);
                    Quiz temp = activeQuestions[i];
                    activeQuestions[i] = activeQuestions[randomIndex];
                    activeQuestions[randomIndex] = temp;
                }
                for (int i = 0; i < 6; i++)
                {
                    Quiz selectedQuestion = activeQuestions[i % questionCount];
                    selectedQuestions.Add(selectedQuestion);
                }
            }
            activeQuestionsArray = selectedQuestions.ToArray();

        }
        else
        {
            Debug.LogError("FetchQuestions script not found in the scene.");
        }

        ShowCurrentQuestion();
        numberOfSlots = activeQuestionsArray.Length+1;
        CreateSlots();
    }

    //Function to Show the Current Question in the Game
    void ShowCurrentQuestion()
    {
        
        
        if (currentQuestionIndex < activeQuestionsArray.Length)
        {
            questionTextComponent.text = activeQuestionsArray[currentQuestionIndex].Q;
            correctAnswer = activeQuestionsArray[currentQuestionIndex].answerKey;

            AudioManagerToJS.Instance.PausAudioToJS();
            AudioManagerToJS.Instance.AudioToJS("QuestionChnage.mp3");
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
                            optionText.text = activeQuestionsArray[currentQuestionIndex].A;
                            break;
                        case 1:
                            optionText.text = activeQuestionsArray[currentQuestionIndex].B;
                            break;
                        case 2:
                            optionText.text = activeQuestionsArray[currentQuestionIndex].C;
                            break;
                        case 3:
                            optionText.text = activeQuestionsArray[currentQuestionIndex].D;
                            break;
                        default:
                            break;
                    }
                }
            }
        }
        else if(currentQuestionIndex == activeQuestionsArray.Length)
        {
            if(score == activeQuestionsArray.Length)
            {
                //Adding Coins on winning the game
                CoinTracker.Instance.AddCoins(20);

                questionTextComponent.text = "You Win" + "\n Your Final Score : " + score;
                StartCoroutine(OnGameComplete());
            }
            else
            {
               

                questionTextComponent.text = "Game Complete" + "\n Your Final Score : " + score;
                StartCoroutine(OnGameComplete());
            }

            for (int i = 0; i < questionTextComponent.transform.childCount; i++)
            {
                Transform optionContainer = questionTextComponent.transform.GetChild(i);

                // Ensure the child object has a text component
                TMP_Text optionText = optionContainer.GetComponentInChildren<TMP_Text>();
                optionText.text = "Options Here";
            }
            QuestionsComplete = true;
            currentQuestionIndex = 0;
        }
    }

    bool callOnce2;

    //Function that check for the Correct Answer and Inactivates other Platforms
    void CheckCorrectPlatform()
    {

        lerpvalue = 1.0f/(activeQuestionsArray.Length);

        isPlayerOnPlatformA = ColliderScripts[0].isPlayerOnPlane;
        isPlayerOnPlatformB = ColliderScripts[1].isPlayerOnPlane;
        isPlayerOnPlatformC = ColliderScripts[2].isPlayerOnPlane;
        isPlayerOnPlatformD = ColliderScripts[3].isPlayerOnPlane;

        if (correctAnswer == null)
        {
            correctAnswer = "B";
        }
        
        if (correctAnswer == "A")
        {
            PlatfromB.SetActive(false);
            PlatfromC.SetActive(false);
            PlatfromD.SetActive(false);
            correctOptionPlatform = PlatfromA;

            if (isPlayerOnPlatformA)
            {
                score++;
                wrongAnswerSelected = false;
                StartLerp(score * lerpvalue);
                ScoreText.text = "Score " + score;
                AudioManagerToJS.Instance.PausAudioToJS();
                AudioManagerToJS.Instance.AudioToJS("rightAnswer.mp3");
            }
            else
            {
                wrongAnswerSelected = true;
                AudioManagerToJS.Instance.PausAudioToJS();
                AudioManagerToJS.Instance.AudioToJS("wrongAnswer.mp3");
            }
            //resetPlayerCollisionBool();
        }
        else if (correctAnswer == "B")
        {
          

            PlatfromA.SetActive(false);
            PlatfromC.SetActive(false);
            PlatfromD.SetActive(false);
            correctOptionPlatform = PlatfromB;

            if (isPlayerOnPlatformB)
            {
                score++;
                wrongAnswerSelected = false;
                StartLerp(score * lerpvalue);
                ScoreText.text = "Score " + score;
                AudioManagerToJS.Instance.PausAudioToJS();

                AudioManagerToJS.Instance.AudioToJS("rightAnswer.mp3");
            }
            else
            {
                wrongAnswerSelected = true;
                AudioManagerToJS.Instance.PausAudioToJS();
                AudioManagerToJS.Instance.AudioToJS("wrongAnswer.mp3");
            }
            //resetPlayerCollisionBool();
        }
        else if (correctAnswer == "C")
        {
            PlatfromA.SetActive(false);
            PlatfromB.SetActive(false);
            PlatfromD.SetActive(false);
            correctOptionPlatform = PlatfromC;

            if (isPlayerOnPlatformC)
            {
                score++;
                wrongAnswerSelected = false;
                StartLerp(score * lerpvalue);
                ScoreText.text = "Score " + score;
                AudioManagerToJS.Instance.PausAudioToJS();

                AudioManagerToJS.Instance.AudioToJS("rightAnswer.mp3");
            }
            else
            {
                wrongAnswerSelected = true;
                AudioManagerToJS.Instance.PausAudioToJS();
                AudioManagerToJS.Instance.AudioToJS("wrongAnswer.mp3");
            }
            //resetPlayerCollisionBool();
        }
        else if (correctAnswer == "D")
        {
            PlatfromA.SetActive(false);
            PlatfromB.SetActive(false);
            PlatfromC.SetActive(false);
            correctOptionPlatform = PlatfromD;

            if (isPlayerOnPlatformD)
            {
                score++;
                wrongAnswerSelected = false;
                StartLerp(score * lerpvalue);
                ScoreText.text = "Score " + score;
                AudioManagerToJS.Instance.PausAudioToJS();

                AudioManagerToJS.Instance.AudioToJS("rightAnswer.mp3");
            }
            else
            {
                wrongAnswerSelected = true;
                AudioManagerToJS.Instance.PausAudioToJS();
                AudioManagerToJS.Instance.AudioToJS("wrongAnswer.mp3");
            }
            //resetPlayerCollisionBool();
        }

        resetPlayerCollisionBool();

        if (score == activeQuestionsArray.Length)
        {
            if (!callOnce2)
            {
                callOnce2 = true;
                AudioManagerToJS.Instance.PausAudioToJS();
                AudioManagerToJS.Instance.AudioToJS("FullPoints.mp3");
                CoinShowerOnWiParticleSysyem.SetActive(true);
                Image handleImage = slider.handleRect.GetComponent<Image>();
                handleImage.sprite = CrownImage;
            }
        }
    }

    public GameObject CoinShowerOnWiParticleSysyem;

    //Function to Show Next Question to the User
    void ShowNextQuestion()
    {

        resetPlatform();
        currentQuestionIndex++;

        ShowCurrentQuestion();
    }

    //Function used to reset the Collision Booleans
    void resetPlayerCollisionBool()
    {
        ColliderScripts[0].resetPlayerCollisionBool();
        ColliderScripts[1].resetPlayerCollisionBool();
        ColliderScripts[2].resetPlayerCollisionBool();
        ColliderScripts[3].resetPlayerCollisionBool();
    }

    //Function Used to reset the Platforms and Shuffle it's Position
    void resetPlatform()
    {
        PlatfromA.SetActive(true);
        PlatfromB.SetActive(true);
        PlatfromC.SetActive(true);
        PlatfromD.SetActive(true);
       // ShowCurrentQuestion();
        ShufflePositions();
    }

    //Function that Shuffles the Platform Positions
    void ShufflePositions()
    {
        Vector3[] initialPositions = new Vector3[PlatformTransforms.Length];

        // Store the initial positions of the cubes
        for (int i = 0; i < PlatformTransforms.Length; i++)
        {
            initialPositions[i] = PlatformTransforms[i].position;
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
        for (int i = 0; i < PlatformTransforms.Length; i++)
        {
            PlatformTransforms[i].position = initialPositions[i];
        }
    }

    //Functions to Fill the Progressbar
    void StartLerp(float Targetfill)
    {
        startTime = Time.time;
        startFill = slider.value;
        StartCoroutine(LerpFill(Targetfill));
    }

    //Functions for Scoreboard which helps to create checkpoints based on the provided number of questions
    void CreateSlots()
    {
        // Check if a parent object is assigned, if not, create an empty parent object
        if (parentObject == null)
        {
            parentObject = new GameObject("SlotsParent");
        }

        float totalRange = maxY - minY;
        float slotDistance = totalRange / (numberOfSlots - 1);

        for (int i = 0; i < numberOfSlots; i++)
        {
            // Instantiate a new instance of the objectToDuplicate
            GameObject newObject = Instantiate(objectToDuplicate, parentObject.transform);

            // Calculate the position based on the index and slot distance
            float yPos = minY + i * slotDistance;

            // Set the position of the new object relative to the parent
            newObject.transform.localPosition = new Vector3(0f, yPos, 0f);
        }
    }

    public void OnTryAgainClicked()
    {
        QuestionsComplete = false;
        activateTimer = false;
        score = 0;
        ScoreText.text = "Score :";
        StartLerp(0);
        resetPlatform();
        currentQuestionIndex = 0;

        questionTextComponent.text = "Questions will appear here";

        for (int i = 0; i < questionTextComponent.transform.childCount; i++)
        {
            Transform optionContainer = questionTextComponent.transform.GetChild(i);

            // Ensure the child object has a text component
            TMP_Text optionText = optionContainer.GetComponentInChildren<TMP_Text>();
            optionText.text = "Options Here";
        }
    }

    public void OnForcedExitGame()
    {
        QuestionsComplete = true;
        currentQuestionIndex = 0;
        activateTimer = false;
        score = 0;
        ScoreText.text = "Score :";
        StartLerp(0);
        resetPlatform();
        questionTextComponent.text = "Questions will appear here";

        for (int i = 0; i < questionTextComponent.transform.childCount; i++)
        {
            Transform optionContainer = questionTextComponent.transform.GetChild(i);

            // Ensure the child object has a text component
            TMP_Text optionText = optionContainer.GetComponentInChildren<TMP_Text>();
            optionText.text = "Options Here";
        }

        ONGameExit.Invoke();
    }

    public void ResetGame()
    {
        QuestionsComplete = false;
        activateTimer = false;
        score = 0;
        ScoreText.text = "Score :";
        StartLerp(0);
        resetPlatform();
        Image handleImage = slider.handleRect.GetComponent<Image>();
        handleImage.sprite = DefaultScoreSprite;
    }

    System.Collections.IEnumerator QuestionTextChanger()
    {
        yield return new WaitForSeconds(2);
        questionTextComponent.text = "Welcome to Pyramid Race, Questions will appear here";
    }

    //Coroutine Used to Show the Correct Platform the Chaneg the Question in the Game
    System.Collections.IEnumerator ShowAnswer()
    {
        yield return new WaitForSeconds(timeToCheckAnswer);
        correctOptionPlatform.SetActive(false);
        correctOptionPlatform.transform.position = CorrectPlatfromPosition;

        if(wrongAnswerSelected == false)
        {
            ShowNextQuestion();
            activateTimer = true;
        }
        else
        {
            TryAgainCanvas.SetActive(true);
        }
    }

    System.Collections.IEnumerator LerpFill(float targetFill)
    {
        float elapsedTime = 0;

        while (elapsedTime < lerpDuration)
        {
            float t = elapsedTime / lerpDuration;
            slider.value = Mathf.Lerp(startFill, targetFill, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        slider.value = targetFill;
    }

    System.Collections.IEnumerator OnGameComplete()
    {
        yield return new WaitForSeconds(2);
        ONGameComplete.Invoke();
        questionTextComponent.text = "Questions will appear here";
        for (int i = 0; i < questionTextComponent.transform.childCount; i++)
        {
            Transform optionContainer = questionTextComponent.transform.GetChild(i);

            // Ensure the child object has a text component
            TMP_Text optionText = optionContainer.GetComponentInChildren<TMP_Text>();
            optionText.text = "Options Here";
        }
    }
}