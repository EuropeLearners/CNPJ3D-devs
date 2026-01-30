using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowInstructionAsPerMode : MonoBehaviour
{

    public GameObject previewModeInstruction;
    public GameObject gameModeInstruction;
  
    public void showRequiredInstruction()
    {
        if (EntryData.isPreviewMode)
        {
            previewModeInstruction.SetActive(true);
        }
        else
        {
            gameModeInstruction.SetActive(true); 
        }
    }

}
