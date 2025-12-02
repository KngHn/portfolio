using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingMapCamera : MonoBehaviour
{
    [SerializeField]
    float maxCameraFieldOfView;
    [SerializeField]
    float moveRange;
    [SerializeField]
    MinimapCamera minimapCamera;
    public float MaxCameraFieldOfView { get { return maxCameraFieldOfView; } }
    public float MoveRange { get { return moveRange; } }
    
    public void SetMoveRange()
    {
        moveRange = maxCameraFieldOfView - minimapCamera.fieldOfView;
    }
}
