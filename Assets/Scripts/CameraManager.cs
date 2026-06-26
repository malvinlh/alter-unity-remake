using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public Camera worldCamera;
    public Camera battleCamera;
    private bool isBattle = false;

    public void CamSwitch()
    {
        if (isBattle)
        {
            worldCamera.depth = 0;
            battleCamera.depth = 1;
            isBattle = false;
        }
        else if (!isBattle)
        {
            worldCamera.depth = 1;
            battleCamera.depth = 0;
            isBattle = true;
        }
    }
}
