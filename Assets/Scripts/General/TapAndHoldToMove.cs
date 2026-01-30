using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
//using ReadyPlayerMe.QuickStart;
using ReadyPlayerMe.Samples.QuickStart;

public class TapAndHoldToMove : MonoBehaviour
{

    public ThirdPersonController playerController;
    private ThirdPersonMovement thirdPersonMovement;

    public float holdDuration = 1.0f; // minimum hold duration in seconds
    public float dragThreshold = 0.1f; // minimum distance moved to be considered a drag

    private float startTime;
    private bool isDragging = false;
    private Vector2 dragStartPosition;


    #region Time Before start running
    bool startRunning;

    public float timeBeforeStartRunning=2;
    float _timeBeforeStartRunning;

    #endregion


    private void Start()
    {
        thirdPersonMovement= GetComponent<ThirdPersonMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if (IsLeftMouseClickAndHold() && !EventSystem.current.IsPointerOverGameObject())
        {
            playerController.yAxisInput = 1;
            playerController.isMouseMovement = true;

            
            _timeBeforeStartRunning -= Time.deltaTime;

            if (_timeBeforeStartRunning < 0)
            {
                thirdPersonMovement.SetIsRunning(true);
            }
        }
        else
        {
            playerController.yAxisInput = 0;
            playerController.isMouseMovement = false;

            _timeBeforeStartRunning = timeBeforeStartRunning;
        }

        if (Input.touches.Length == 2)
        {
            thirdPersonMovement.jumpTrigger = true;
        }
       



    }

    bool IsLeftMouseClickAndHold()
    {
        if (Input.GetMouseButtonDown(0))
        {
            startTime = Time.time;
            dragStartPosition = Input.mousePosition;
        }

        if (Input.GetMouseButton(0) && (Time.time - startTime) >= holdDuration)
        {
            // Left mouse button is held down for the specified duration
            if (isDragging)
            {
                // Mouse is being dragged
                return false;
            }
            else
            {
                // Mouse is held in the same position
                return true;
            }
        }

        if (Input.GetMouseButton(0) && Vector2.Distance(Input.mousePosition, dragStartPosition) >= dragThreshold)
        {
            // Mouse is being dragged
            isDragging = true;
        }
        else
        {
            // Mouse is held in the same position
            isDragging = false;
        }

        return false;
    }
}
