using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InstructionsPanelOpner : MonoBehaviour
{

    public GameObject PlayerPrefab;
    public GameObject MobileInstructionsPanel;
    public GameObject DesktopInstructionsPanel;
    public GameObject Pointer;
    public Button StartButton;
    private bool callOnce;
    private bool isMobile;

    // Start is called before the first frame update
    void Start()
    {
        MobileInstructionsPanel.SetActive(false);
        DesktopInstructionsPanel.SetActive(false);
        Pointer.SetActive(false);
        if (Application.isMobilePlatform)
        {
            isMobile = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!callOnce)
        {
            if (PlayerPrefab == null)
            {
                PlayerPrefab = GameObject.FindWithTag("Player");
            }
            else if (PlayerPrefab != null && isMobile == true)
            {
                MobileInstructionsPanel.SetActive(true);
                callOnce = true;
            }
            else if(PlayerPrefab != null && isMobile == false)
            {
                DesktopInstructionsPanel.SetActive(true);
                callOnce = true;
            }
        }
    }

    public void PointerPlacement()
    {
        Pointer.SetActive(true);
        Pointer.transform.position = new Vector3((Random.Range(0.5f, 7.5f)), 0, Random.Range(35f, 50f));
    }
}
