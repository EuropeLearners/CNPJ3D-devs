using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayVideoInAD : MonoBehaviour
{
    public MarksAssets.VideoPlayerWebGL.VideoPlayerWebGL videoA;
    public string videoURL;

    // Update is called once per frame
    public void playVideo()
    {
        videoA.URL = videoURL;
        videoA.gameObject.SetActive(false);
        videoA.GetComponent<MarksAssets.VideoPlayerWebGL.VideoPlayerWebGL>().changeVideo();
        videoA.gameObject.SetActive(true);
        videoA.GetComponent<MarksAssets.VideoPlayerWebGL.VideoPlayerWebGL>().changeVideo();

    }
}
