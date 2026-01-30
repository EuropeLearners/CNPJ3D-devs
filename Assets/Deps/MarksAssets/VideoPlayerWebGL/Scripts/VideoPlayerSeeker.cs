using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class VideoPlayerSeeker : MonoBehaviour
{
    public UnityEvent videoCompleted;

    public MarksAssets.VideoPlayerWebGL.VideoPlayerWebGL videoPlayer;
    Slider slider;

   

    private bool isDragging = false;

    void Start()
    {
        slider = GetComponent<Slider>();
        // Optional: Adjust slider to match video length if needed
        slider.minValue = 0;
        slider.maxValue = 1;


        // Initialize slider position
        UpdateSliderPosition();
    }

    void Update()
    {
        // Update slider based on video playback if not dragging
        if (!isDragging && videoPlayer.IsPlaying())
        {
            UpdateSliderPosition();
        }

        
    }

    private void UpdateSliderPosition()
    {
        slider.value = (float)(videoPlayer.Time() / videoPlayer.Length());
       //   slider.value =.25f;
    }

    public void HandleSliderChanged(float value)
    {
       // Debug.Log("HandleSliderChanged");
        if (isDragging)
        {
            // Calculate the video time based on slider value
            double time = value * videoPlayer.Length();
            SeekToTime(time);
          //  OnEndDrag();
        }
    }

 

    public void OnBeginDrag()
    {
      

        // Called when user starts dragging the slider
        isDragging = true;
      //  Debug.Log("OnBeginDrag");

        HandleSliderChanged(slider.value);
    }

    public void OnEndDrag()
    {
        // Called when user stops dragging the slider
        isDragging = false;
      // Debug.Log("OnEndDrag");
    }

    public void SeekToTime(double time)
    {
        videoPlayer.Time(time);
        videoPlayer.Play();
        // Call your function that needs the video time as input here
        // For example: CustomFunction(time);
    }

    // Implement your custom function that takes the video time as an argument
    private void CustomFunction(double videoTime)
    {
        // Your code here
    }

    
}
