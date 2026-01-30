using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelProgressVisualizerManager : MonoBehaviour
{



    public CoursePath coursePath;
    public GameObject allContent;
    public GameObject progressBarPrefab;

    

    

    public static LevelProgressVisualizerManager Instance;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    
    

    int counter=0;
    List<GameObject> allButtons= new List<GameObject>() ;
    public void InitiateVisualizer(int currentStep)
    {
        if (allButtons.Count > 0)
        {
            foreach (var item in allButtons)
            {
                Destroy(item);
            }
        }
       
        for (int i = coursePath.modules.Count - 1; i >= 0; i--)

        {
            counter++;
            GameObject levelButtonUnit = Instantiate(progressBarPrefab);
           // Debug.Log("add0");
            allButtons.Add(levelButtonUnit);


            levelButtonUnit.transform.parent = allContent.transform;
            levelButtonUnit.transform.localScale = new Vector3(1, 1, 1);

            levelButtonUnit.GetComponent<StagesInProgress>().stageName.text = coursePath.modules[i].name;
            levelButtonUnit.GetComponent<StagesInProgress>().stageNumber = i+1;
            levelButtonUnit.GetComponent<StagesInProgress>().actionButton.onClick.AddListener(levelButtonUnit.GetComponent<StagesInProgress>().changeStage);
            // Debug.Log(currentStep+"  "+ i);

            levelButtonUnit.GetComponent<StagesInProgress>().indicator.gameObject.SetActive(false);
            if (currentStep == i)
            {
                levelButtonUnit.GetComponent<StagesInProgress>().indicator.gameObject.SetActive(true);
            }
        }

        allContent.GetComponent<RectTransform>().sizeDelta = new Vector2(300, coursePath.modules.Count*70);

    }


   

   
}
