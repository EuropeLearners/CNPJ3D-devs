using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CourseBioRoom : MonoBehaviour
{

    public ImageBatchLoaderDemo imageLoader;
    public MarksAssets.VideoPlayerWebGL.VideoPlayerWebGL videoBanner;

    public TMP_Text authorText;
    public TMP_Text courseText;
    public TMP_Text buildingNameText;

    public GameObject buyNewButton;

    public static CourseData courseData;



    public void processCourseData(string courseDataJSON)
    {
        courseData = JsonUtility.FromJson<CourseData>(courseDataJSON);
        populateData();

    }

    void populateData()
    {
        //Loading Image
        imageLoader.m_ImageUrls[0] = courseData.profileImg;
        imageLoader.m_ImageUrls[1] = courseData.courseImg;

        imageLoader.LoadImagesByUrl();

        //Loading Video

        videoBanner.URL = courseData.introVideo;
        videoBanner.gameObject.SetActive(true);

        //Loading Text
        authorText.text = courseData.aboutMe;
        courseText.text = courseData.courseDesc;
        buildingNameText.text = courseData.buildingName;

        
    }

    public void buyNowButtonClicked()
    {
        Debug.Log(courseData.buyNowUrl);
        buyNewButton.GetComponent<OpenURL>().onSamePage = true;
        buyNewButton.GetComponent<OpenURL>().OpenWebPage(courseData.buyNowUrl);
    }

}

[SerializeField]
public class CourseData
{
    public string slug ;
    public string profileImg ;
    public string aboutMe ;
    public string courseImg ;
    public string courseDesc ;
    public string introVideo ;
    public string buildingName;
    public string creatorID ;
    public string buyNowUrl;
}
