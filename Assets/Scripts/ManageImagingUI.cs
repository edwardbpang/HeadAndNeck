using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class ManageImagingUI : MonoBehaviour
{
    private GameObject sceneManager; //Main Camera
    [SerializeField] private Sprite[] patientImages;

    void BackToPhysicalExam()
    {
        if (sceneManager == null)
        {
            sceneManager = GameObject.FindGameObjectWithTag("MainCamera");
        }
        ManagePatientRoomScene managePatientRoomScene = sceneManager.GetComponent<ManagePatientRoomScene>();
        managePatientRoomScene.BackToPhysicalExam();
    }



}
