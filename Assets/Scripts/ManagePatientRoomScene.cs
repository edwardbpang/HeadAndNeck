using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Reflection;

public class ManagePatientRoomScene : MonoBehaviour
{
    private Animator cameraAnimator;//this script is component of camera

    //***in different pt-specific scenes yet to be loaded, so need to load after game start or link via script//
    public GameObject dialoguePanel;//***
    public GameObject physicalExamPanel;//***
    public GameObject imagingPanel;//***
    public GameObject mainUIPanel;//***

    [SerializeField] private Animator patientAnimator;
    [SerializeField] private GameObject patient;

    private Animator curtainAnimator; // jay: put this in here because compiler error saying this needed to be invoked somehwere

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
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
        StartCoroutine(LoadNextPatient());
    }

    IEnumerator LoadNextPatient()
    {
        yield return new WaitForSeconds(2f);
        if (ScoreTracker.patientIndex!=0)
        {
            SceneManager.LoadScene(ScoreTracker.patientIndex + 6, LoadSceneMode.Additive);
        }
        yield return null;
        //wait a frame for scene to load, then populate UI panels
        if (physicalExamPanel == null)
        {
            physicalExamPanel = GameObject.FindGameObjectWithTag("PhysicalExamUI");
        }
        if (imagingPanel == null)
        {
            imagingPanel = GameObject.FindGameObjectWithTag("ImagingUI");
        }
        if (mainUIPanel == null)
        {
            mainUIPanel = GameObject.FindGameObjectWithTag("MainUI");
        }

        if (imagingPanel != null && imagingPanel.activeSelf)
        {
            imagingPanel.SetActive(false);
        }
        if (physicalExamPanel != null && physicalExamPanel.activeSelf)
        {
            physicalExamPanel.SetActive(false);
        }
        if (dialoguePanel == null)
        {
            dialoguePanel = GameObject.FindGameObjectWithTag("DialogueBox");
        }

        patient = GameObject.FindGameObjectWithTag("Patient");

        patientAnimator = patient.GetComponent<Animator>();

        patientAnimator.enabled = true;
    }


    public void EnterRoom()
    {
        StartCoroutine(CurtainThenZoom());
        StartCoroutine(ShowExamBts(3f));//until end of LoadNextPatient
    }

    IEnumerator CurtainThenZoom()
    {
        CurtainManager.OpenCurtains();
        yield return new WaitUntil(() => CurtainManager.curtainsOpen == 1);//curtain fully open
        cameraAnimator.enabled = true;//zoom into room
    }
    

    IEnumerator ShowExamBts(float delay)
    {
        cameraAnimator.SetBool("ImagingActive", false);
        if (imagingPanel != null && imagingPanel.activeSelf)
        {
            imagingPanel.SetActive(false);
        }
        yield return new WaitForSeconds(delay);//add animation event
        physicalExamPanel.SetActive(true);
        mainUIPanel.SetActive(true);
    }

    public void FurtherTests()
    {
        StartCoroutine(ImagingSequence());
    }

    IEnumerator ImagingSequence()
    {
        physicalExamPanel.SetActive(false);
        mainUIPanel.SetActive(false);
        dialoguePanel.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        cameraAnimator.SetBool("ImagingActive", true);
        yield return new WaitForSeconds(1.5f);
        imagingPanel.SetActive(true);
    }

    public void BackToPhysicalExam()
    {
        StartCoroutine(ShowExamBts(2f));
        dialoguePanel.SetActive(true);
        mainUIPanel.SetActive(true);
    }


    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

}
