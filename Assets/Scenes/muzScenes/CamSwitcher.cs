using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CamSwitcher : MonoBehaviour
{
    public Transform Player;
    public CinemachineVirtualCamera actionCam;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            actionCam.Priority = 1;
        }

    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            actionCam.Priority = 0;
        }
    }
}
