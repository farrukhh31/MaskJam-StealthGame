using UnityEngine;
using Cinemachine;

public class RoomTrigger : MonoBehaviour
{
    public CinemachineVirtualCamera roomCam;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CameraManager.Instance.SwitchToCamera(roomCam);
            Debug.Log("Player Entered Trigger");
        }
    }
}
