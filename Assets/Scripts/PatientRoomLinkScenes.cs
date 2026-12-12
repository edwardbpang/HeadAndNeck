using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class PatientRoomLinkScenes : MonoBehaviour
//iteration 2: on empty active GameObject panel of the loaded patient-specific scene
//this way can serialize each panel BEFORE gameplay
//will need to load camera during gameplay this way finding 1 object across scenes rather than 5
{
    //from scene 2
    private ManagePatientRoomScene managePatientRoomScene;
    private GameObject roomCamera;
    //from patient-specific scene
    public GameObject[] patientPanels;
    //0 dialogue; 1 physexam; 2 imaging


    void OnEnable()
    {
        roomCamera = GameObject.FindGameObjectWithTag("MainCamera");
        LinkPatientPanels();
    }

    public GameObject RefPanels(int i)
    {
        //find panels from new loaded patient scene
        return patientPanels[i];
    }

    public void LinkPatientPanels()
    {
        managePatientRoomScene = roomCamera.GetComponent<ManagePatientRoomScene>();

        managePatientRoomScene.dialoguePanel = RefPanels(0);
        managePatientRoomScene.physicalExamPanel = RefPanels(1);
        managePatientRoomScene.imagingPanel = RefPanels(2);
    }

}


//iteration 1: on main camera of Scene 2 empty patient room
//script is enabled only when patient specific scene is done loading
//to facilitate realtime references between scenes during gameplay