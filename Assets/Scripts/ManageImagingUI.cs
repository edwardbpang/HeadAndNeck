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
    public GameObject radNote;
    public GameObject imagingBtText;
    public GameObject radNoteBtText;
    private int currentImageIndex = 0;

    void OnEnable()
    {
        imageFrame.SetActive(false);
        radNote.SetActive(false);        
    }

    void Update()
    {
        imageFrame.GetComponent<Image>().sprite = patientImages[currentImageIndex];
    }

    public void CTButton()
    {
        imagingBtText.SetActive(true);
        radNote.SetActive(false);
        imageFrame.SetActive(!imageFrame.activeSelf);
        radNoteBtText.SetActive(false);
    }

    public void RadNoteButton()
    {
        imagingBtText.SetActive(true);
        imageFrame.SetActive(false);
        radNote.SetActive(!radNote.activeSelf);
        radNoteBtText.SetActive(false);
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
