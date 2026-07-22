using UnityEngine;
using Cinemachine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance;

    public int activePriority = 20;
    public int inactivePriority = 5;

    private CinemachineVirtualCamera currentCamera;
    private CinemachineVirtualCamera previousCamera;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void SwitchToCamera(CinemachineVirtualCamera newCam)
    {
        if (currentCamera == newCam)
        {
            // If the camera is already active, switch back to previous
            if (previousCamera != null)
            {
                currentCamera.Priority = inactivePriority;
                var temp = currentCamera;
                currentCamera = previousCamera;
                previousCamera = temp;
                currentCamera.Priority = activePriority;
            }
            return;
        }

        // Normal switch: store current as previous
        if (currentCamera != null)
        {
            previousCamera = currentCamera;
            currentCamera.Priority = inactivePriority;
        }

        currentCamera = newCam;
        currentCamera.Priority = activePriority;
    }
}
