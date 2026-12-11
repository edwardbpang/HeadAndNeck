using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class PatientRoomLinkScenes : MonoBehaviour
//iteration 2: on patientUI panel of the loaded patient-specific scene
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
        managePatientRoomScene = GetComponent<ManagePatientRoomScene>();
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
        mps = roomCamera.GetComponent<ManagePatientRoomScene>();

        GameObject mps.dialoguePanel = RefPanels[0];
        GameObject mps.physicalExamPanel = RefPanels[1];
        GameObject mps.imagingPanel = RefPanels[2];
    }

}


//iteration 1: on main camera of Scene 2 empty patient room
//script is enabled only when patient specific scene is done loading
//to facilitate realtime references between scenes during gameplay