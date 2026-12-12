using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Reflection;

public class ManagePatientRoomScene : MonoBehaviour
//on main camera of Scene 2 empty patient room
{
    private PatientRoomLinkScenes patientRoomLinkScenes;
    private AnimationEvents animationEvents;

    public static bool patientRoomLoaded = false;
    private Animator cameraAnimator;//this script is component of camera
    public GameObject mainUIPanel;
    public GameObject panel;

    //***in different pt-specific scenes yet to be loaded, so need to load after game start or link via script//
    public GameObject dialoguePanel;
    public GameObject physicalExamPanel;
    public GameObject imagingPanel;
    public Animator patientAnimator;
    public GameObject patient;

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        animationEvents = GetComponent <AnimationEvents>();
        ManageDialogueBox.chartMinimized = 0;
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
        
        //CurtainManager.CloseCurtains(); //close curtain
        patientRoomLoaded = true; //signal for title split sequence to start
        StartCoroutine(LoadNextPatient());
    }

    IEnumerator LoadNextPatient()
    {
        yield return new WaitUntil(() => AnimationEvents.gameStarted == 2); //start bt pressed
        if (ScoreTracker.patientIndex!=0)
        {
            SceneManager.LoadScene(ScoreTracker.patientIndex + 6, LoadSceneMode.Additive);
        }
        yield return new WaitUntil(() => imagingPanel != null);
        dialoguePanel.SetActive(true);
        patientAnimator.enabled = true;
        yield return new WaitUntil(() => ManageDialogueBox.chartMinimized == 1); //keep closed for transition

        CurtainManager.OpenCurtains();
        yield return new WaitUntil(() => CurtainManager.curtainsOpen == 1);//true; curtain fully open
        
        cameraAnimator.enabled = true;//zoom into room anim MainCameraMoveAfterCurtain
        Debug.Log ("step 1 done");
        StartCoroutine(ShowExamBts());
        Debug.Log("yuh");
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
        yield return null;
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

    //for jay
    public void EnterRoom()
    {
        StartCoroutine(CameraIntoRoom());
    }

    public IEnumerator CameraIntoRoom()
    {
        CurtainManager.OpenCurtains();
        yield return null;
    }


    //

    /*public void LinkPatientScene()
    {
        dialoguePanel = panel.GetComponent<PatientRoomLinkScenes>().dialoguePanel;
        physicalExamPanel = panel.GetComponent<PatientRoomLinkScenes>().physicalExamPanel;
        imagingPanel = panel.GetComponent<PatientRoomLinkScenes>().imagingPanel;
        patient = panel.GetComponent<PatientRoomLinkScenes>().patient;
        patientAnimator = patient.GetComponent<Animator>();
        patientAnimator.enabled = true;
    }*/

}
