using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using System.Numerics;

public class ManageImagingUI : MonoBehaviour
{
    public GameObject leaveBlank; //Main Camera
    [SerializeField] private Sprite[] patientImages;
    public GameObject imageFrame;
    private int currentImageIndex = 0;

    void OnEnable()
    {
        if (ManageActivePatient.patientIndex == 1)
        {
            return;
        }
        
    }

    void Update()
    {
        imageFrame.GetComponent<Image>().sprite = patientImages[currentImageIndex];
    }

    public void ScrollImage()
    {
        currentImageIndex += (int)Input.mouseScrollDelta.y;
        currentImageIndex = Mathf.Clamp(currentImageIndex, 0, patientImages.Length - 1);

        Debug.Log("currentImageIndex: " + currentImageIndex);
    }

    public void BackToPhysicalExam()
    {
        if (leaveBlank == null)
        {
            leaveBlank = GameObject.FindGameObjectWithTag("MainCamera");
        }
        ManagePatientRoomScene managePatientRoomScene = leaveBlank.GetComponent<ManagePatientRoomScene>();
        managePatientRoomScene.BackToPhysicalExam();
    }

}
