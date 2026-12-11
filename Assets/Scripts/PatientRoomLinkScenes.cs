using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class PatientRoomLinkScenes : MonoBehaviour
//iteration 2: on patient GameObject of the loaded patient-specific scene
//this way can serialize each panel BEFORE gameplay
//will need to load camera during gameplay this way finding 1 object across scenes rather than 5
{
    //from scene 2
    private ManagePatientRoomScene managePatientRoomScene;
    //private GameObject roomCamera;
    //from patient-specific scene
    public GameObject dialoguePanel;
    public GameObject physicalExamPanel;
    public GameObject imagingPanel;
    public GameObject mainUIPanel;
    public GameObject patient;


    void OnEnable()
    {
        managePatientRoomScene = GetComponent<ManagePatientRoomScene>();
        //roomCamera = GameObject.FindGameObjectWithTag("MainCamera");
    }

    public void LinkPatientPanels()
    {
        //find panels from new loaded patient scene
        if (dialoguePanel == null || physicalExamPanel == null || imagingPanel == null || mainUIPanel == null)
        {
            Debug.Log("Load Yer Panels Dewd");
            return; //end method
        }
    }
}


//iteration 1: on main camera of Scene 2 empty patient room
//script is enabled only when patient specific scene is done loading
//to facilitate realtime references between scenes during gameplay