using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System.Runtime.InteropServices;

public class CourseStepManager : MonoBehaviour
{
    //Stages will be the ones present in expereince e.g : coinMania,5S, video,pdf etc
    //Steps are the one which will be coming from API : 


    public static CourseStepManager Instance;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }


    public TextAsset text_Files;

    public int currentStep = 1;


    CoursePath coursePath;
    public static PlayerDataCall playerDataAll;

    public GameObject[] allStages = new GameObject[0];

    public CourseStagesExecution courseStagesGamesExecution;

    [DllImport("__Internal")]
    private static extern void CourseProgressUpdate(int Level);

    [DllImport("__Internal")]
    private static extern void ResetScene();


    private void Start()
    {
        #if UNITY_EDITOR
                if (Application.isEditor)
                {
                    ProcessCoursePath(text_Files.ToString());
                }
        #endif
       

    }
    public void ProcessCoursePath(string coursePathJSON)
    {
      
        coursePath = JsonUtility.FromJson<CoursePath>(coursePathJSON);

        if (coursePath.modules.Count > currentStep)
        {
        //    CourseStepManager.Instance.currentStep = 1;
          //  CourseStepManager.Instance.jumpToModule();
        }
        // If Level progress is more than number of module due to editing than back to level 1

      

#if UNITY_EDITOR
        RunCoursePath(currentStep);
#endif
    }

    public void ProcessPlayerData(string playerData)
    {

     
        playerDataAll = JsonUtility.FromJson<PlayerDataCall>(playerData);

        currentStep = playerDataAll.courseProgress.level;
    
        RunCoursePath(currentStep);

    }

    public void jumpToModule()
    {
        if (!Application.isEditor)
        {
            CourseProgressUpdate(currentStep);
        }
        //RunCoursePath(currentStep);

        StartCoroutine( ResetSceneWithDelay());
    }

     IEnumerator ResetSceneWithDelay()
     {
        yield return new WaitForSeconds(3);
        Application.ExternalEval("window.open('" + Application.absoluteURL + "','_self')");

        // ResetScene();
    }



    public UnityEvent stageCompletionNotification;
    public void StageCompletedNotification()
    {

        stageCompletionNotification.Invoke();


    }

    public void StageCompleted()
    {
        currentStep++;

        if (!Application.isEditor)
        {
            CourseProgressUpdate(currentStep);
        }

        if (currentStep == coursePath.modules.Count + 1)
        {
            courseStagesGamesExecution.closeAllStage.Invoke();

            LJCompleted();
        }
        else
        {
            RunCoursePath(currentStep);
        }
    }

    public void RunCoursePath(int currentStep)
    {
        //As array start from 0 but our API level is int hence can only start with 1
        currentStep = currentStep - 1;


        // Enable bottom left menu for showing LJ
        LevelProgressVisualizerManager.Instance.coursePath = coursePath;
        LevelProgressVisualizerManager.Instance.InitiateVisualizer(currentStep);

        if (coursePath.modules[currentStep].type == "Game")
        {            
            executeGameStep(coursePath.modules[currentStep].experience);
        }
        if (coursePath.modules[currentStep].type == "Video")
        {
            exceuteVideoStep(coursePath.modules[currentStep].location, coursePath.modules[currentStep].url);
        }
        if (coursePath.modules[currentStep].type == "PDF")
        {
            exceutePDFStep(coursePath.modules[currentStep].location, coursePath.modules[currentStep].url);

        }

    }

    public void executeGameStep( string gameName)
    {
        
        if(gameName=="Coin Mania")
        {
            courseStagesGamesExecution.closeAllStage.Invoke();
            courseStagesGamesExecution.stageCoinManiaStart.Invoke();
        }
        if (gameName == "5S")
        {
            courseStagesGamesExecution.closeAllStage.Invoke();
            courseStagesGamesExecution.stage5SStart.Invoke();

        }
        if (gameName == "Zero Waste")
        {
            courseStagesGamesExecution.closeAllStage.Invoke();
            courseStagesGamesExecution.stageZeroWasteStart.Invoke();

        }

        if (gameName == "Pyramid Race")
        {
            courseStagesGamesExecution.closeAllStage.Invoke();
            courseStagesGamesExecution.stagePyramidRaceStart.Invoke();
            FindObjectOfType<UpdatedPlatformChecker>().currentTopic= coursePath.modules[currentStep-1].categoryName;
        }

        if (gameName == "Meeting Room")
        {
            courseStagesGamesExecution.closeAllStage.Invoke();
            courseStagesGamesExecution.stageMeetingRoomStart.Invoke();

        }

    }

    public MarksAssets.VideoPlayerWebGL.VideoPlayerWebGL videoA;
    public MarksAssets.VideoPlayerWebGL.VideoPlayerWebGL videoB;

    public Paroxe.PdfRenderer.PDFViewer PDFViewer;

    public GameObject pdfSpot_A;
    public GameObject pdfSpot_B;

    public void exceuteVideoStep(string area , string videoURL)
    {

        courseStagesGamesExecution.closeAllStage.Invoke();
        if (area.ToLower() == "a")
        {
            Debug.Log("video" + videoURL);
            videoA.URL = videoURL;
            videoA.gameObject.SetActive(false);
            videoA.GetComponent<MarksAssets.VideoPlayerWebGL.VideoPlayerWebGL>().changeVideo();
            videoA.gameObject.SetActive(true);
            videoA.GetComponent<MarksAssets.VideoPlayerWebGL.VideoPlayerWebGL>().changeVideo();
        }   

        if (area.ToLower() == "b")
        {
            Debug.Log("video" + videoURL);
            videoB.URL = videoURL;
            videoB.gameObject.SetActive(false);
            videoB.GetComponent<MarksAssets.VideoPlayerWebGL.VideoPlayerWebGL>().changeVideo();
            videoB.gameObject.SetActive(true);
            videoB.GetComponent<MarksAssets.VideoPlayerWebGL.VideoPlayerWebGL>().changeVideo();

        }

    }

    public void exceutePDFStep(string area, string PDFURL)
    {
        courseStagesGamesExecution.closeAllStage.Invoke();
        if (area.ToLower() == "a")
        {
            pdfSpot_A.SetActive(true);
           // PDFViewer.gameObject.SetActive(false);
            PDFViewer.FileURL = PDFURL;
            
        }

        if (area.ToLower() == "b")
        {
            pdfSpot_B.SetActive(true);
           // PDFViewer.gameObject.SetActive(false);
            PDFViewer.FileURL = PDFURL;
            
        }
    }

    public GameObject learningJourneyCompleted;

    public void LJCompleted()
    {
        learningJourneyCompleted.SetActive(true);
        Debug.Log("LJCompleted");
    }


}


#region Course Path

[System.Serializable]

public class CoursePath
{
    public string name ;
    public string email ;
    public string inCharge ;
    public string description ;
    public List<Module> modules ;
    public string slug ;
    public string creatorID ;

    public string id ;

   
}

[System.Serializable]
public class Module
{
    public string name ;
    public string type ;
    public string experience ;
    public string category ;
    public string categoryName;
    public string location ;
    public string description ;
    public string url ;
}

#endregion

#region player JSON

[System.Serializable]

public class CourseProgress
{
    public string id;
    public int level;    
}

[System.Serializable]
public class PlayerDataCall
{
    public string name;
    public string email;
    public string avatarUrl;
    public CourseProgress courseProgress;
}

#endregion