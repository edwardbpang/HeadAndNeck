using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Reflection;//?? what is this for -elli

public class ManagePatientRoomScene : MonoBehaviour
//on main camera of Scene 2 empty patient room
{
    private PatientRoomLinkScenes patientRoomLinkScenes;

    public static bool patientRoomLoaded = false;
    private Animator cameraAnimator;//this script is component of camera
    
    //***in different pt-specific scenes yet to be loaded, so need to load after game start or link via script//
    public GameObject dialoguePanelTest;
    private GameObject physicalExamPanel;
    private GameObject imagingPanel;
    private GameObject mainUIPanel;
    private Animator patientAnimator;
    private GameObject patient;

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        patientRoomLinkScenes = GetComponent<PatientRoomLinkScenes>();
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log(ScoreTracker.patientIndex);

        if (scene.buildIndex != 2)
        {
            return;
        }

        cameraAnimator = GetComponent<Animator>(); //specific scene mgmt script on Camera
        cameraAnimator.enabled = false; //no zoom in yet
        
        CurtainManager.CloseCurtains(); //close curtain
        patientRoomLoaded = true; //signal for title split sequence to start
        StartCoroutine(LoadNextPatient());
        StartCoroutine(ShowExamBts());
    }

    IEnumerator LoadNextPatient()
    {
        yield return new WaitUntil(() => AnimationEvents.gameStarted == 1); //start bt pressed
        if (ScoreTracker.patientIndex!=0)
        {
            SceneManager.LoadScene(ScoreTracker.patientIndex + 6, LoadSceneMode.Additive);
        }
        yield return null; //wait a frame for scene to load, then populate UI panels
        
        LinkPatientScene();
        yield return new WaitForSeconds(2f); //keep closed for transition

        CurtainManager.OpenCurtains();
        yield return new WaitUntil(() => CurtainManager.curtainsOpen == 1);//true; curtain fully open
        
        cameraAnimator.enabled = true;//zoom into room anim MainCameraMoveAfterCurtain
    }

    public void ShowPatientExam()
    {
        StartCoroutine(ShowExamBts());
    }

    IEnumerator ShowExamBts()
    {
        imagingPanel.SetActive(false);
        yield return null;
        cameraAnimator.SetBool("ImagingActive", false);
        yield return new WaitUntil(() => animationEvents.cameraOnPatient == 1); //true
        physicalExamPanel.SetActive(true);
        mainUIPanel.SetActive(true);
        dialoguePanel.SetActive(true);
    }

    public void FurtherTests()
    {
        StartCoroutine(ShowImagingMonitor());
    }

    IEnumerator ShowImagingMonitor()
    {
        physicalExamPanel.SetActive(false);
        mainUIPanel.SetActive(false);
        dialoguePanel.SetActive(false);
        yield return null;
        cameraAnimator.SetBool("ImagingActive", true);
        yield return new WaitUntil(() => animationEvents.cameraOnMonitor == 1); //true
        imagingPanel.SetActive(true);
    }

    public void LinkPatientScene()
    {
        dialoguePanel = patientRoomLinkScenes.dialoguePanel;
        physicalExamPanel = patientRoomLinkScenes.physicalExamPanel;
        imagingPanel = patientRoomLinkScenes.imagingPanel;
        mainUIPanel = patientRoomLinkScenes.mainUIPanel;
        patient = patientRoomLinkScenes.patient;
        patientAnimator = patient.GetComponent<Animator>();
        patientAnimator.enabled = true;
    }

}
