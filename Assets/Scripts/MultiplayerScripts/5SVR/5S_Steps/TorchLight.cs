using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using com.ootii.Cameras;

public class TorchLight : MonoBehaviour
{
    public void startTorch()
    {
        CameraController.Instance.Anchor.GetComponent<LeaderOptions>().startLeaderTorch();
        

    }
}
