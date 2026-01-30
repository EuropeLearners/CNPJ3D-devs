using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Runtime.InteropServices;

public class LevelProgressBar : MonoBehaviour
{
    public Slider LevelBar;
    public string[] levelTexts;
    public GameObject LevelProgresssBar;
    public GameObject barOpener;
    public Animator BarAnimClip;

    public UnityEvent callOnDelay;

    private int UpdatedLevel;

    //public Text CurrentLevelText;
    //public Text PreviousLevelText;
    //public Text NextLevelText;
    //public int currentLevel;

    public static LevelProgressBar Instance;

    [DllImport("__Internal")]
    private static extern void ResetScene();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    //Fetch the Player's initial Data and Update the Progress Bar
    private void Start()
    {
        Invoke("CheckLevelProgress", 0);
        Invoke("ProgressInitializer", 0);
    }

    //Check the Stage/Level of the Player
   /* public void CheckLevelProgress(int currentLevel)
    {
        if (currentLevel == 0)
        {
            LevelBar.value = 0f;
        }
        else if (currentLevel == 1)
        {
            LevelBar.value = 0.1f;
        }
        else if (currentLevel == 2)
        {
            LevelBar.value = 0.4f;
        }
        else if (currentLevel == 3)
        {
            LevelBar.value = 0.8f;
        }
        else if (currentLevel == 4)
        {
            LevelBar.value = 1.0f;
        }
    }
   */
    //Taking inputLevel Value
    public void UpdateintLevel(int newLevel)
    {
        UpdatedLevel = newLevel ;
    }

    // Update Level and Reloading Scene (if Yes Pressed)
    public void UpdateLevelProgress()
    {
        PlayerJSONUpdate.Instance.LevelProgress("block1", UpdatedLevel);
        Debug.Log(UpdatedLevel);


        StartCoroutine(ResetSceneDelay());



#if UNITY_EDITOR
        string currentScene;
        currentScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentScene);
        Debug.Log("Working");
#endif
    }

    // Scene reset after changing level
    IEnumerator ResetSceneDelay()
    {
        yield return new WaitForSeconds(2f);

        if (!Application.isEditor)
        {
            ResetScene();
        }
        
      //  callOnDelay.Invoke();
    }

    //Function to initialize the Coroutine and Enable Progress Bar
   /* public void ProgressInitializer()
    {
        barOpener.SetActive(false);
        LevelProgresssBar.SetActive(true);
        StartCoroutine(toggleOnDelay());
    }*/

    //Function to CloseProgressBar
    public void CloseProgressBar()
    {
        StopCoroutine(toggleOnDelay());
        LevelProgresssBar.SetActive(false);
        barOpener.SetActive(true);
    }

    //Coroutine to AutoClose ProgressBar
    IEnumerator toggleOnDelay()
    {
        yield return new WaitForSeconds(8f);
        BarAnimClip.SetTrigger("StartAnim");
        Invoke("CloseProgressBar", 0);
    }








//...............Old Level Progress Bar Code..............................

    /*public void CheckLevelProgress(int currentLevel)
    {

        StartCoroutine(toggleOnDelay());

        if (currentLevel == 0)
        {
            LevelBar.value = 0;
            PreviousLevelText.text = levelTexts[currentLevel];
            CurrentLevelText.text = levelTexts[currentLevel + 1];
            NextLevelText.text = levelTexts[currentLevel + 2];
        }
        else if (currentLevel != 0 && currentLevel < levelTexts.Length - 1)
        {
            PreviousLevelText.text = levelTexts[currentLevel - 1];
            CurrentLevelText.text = levelTexts[currentLevel];
            NextLevelText.text = levelTexts[currentLevel + 1];
            StartCoroutine(FillLevelBarbyHalf());
        }
        else if (currentLevel != 0 && currentLevel == levelTexts.Length - 1)
        {
            PreviousLevelText.text = levelTexts[currentLevel - 2];
            CurrentLevelText.text = levelTexts[currentLevel - 1];
            NextLevelText.text = levelTexts[currentLevel];
            LevelBar.value = 1.0f;
        }
    }

    //Coroutine to fill the Bar by 50%
    IEnumerator FillLevelBarbyHalf()
    {
        
        LevelBar.value = 0;
        yield return new WaitForSeconds(0.5f);
        LevelBar.value = 0.5f;

        float value=0;
        float startValue = 0f;
        float endValue = 0.5f;
        float duration = 1f;
        float startTime = Time.time;

        while (value < endValue)
        {
            LevelBar.value = value;
            float t = (Time.time - startTime) / duration;
            value = Mathf.Lerp(startValue, endValue, t);
            yield return null;
        }

        value = endValue;
    }*/
}
