using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Reflection;

public class ManagePatientRoomScene : MonoBehaviour
{
    private Animator curtainAnimator;
    private Animator cameraAnimator;
    public GameObject dialoguePanel;
    public GameObject physicalExamPanel;
    public GameObject imagingPanel;
    public GameObject mainUIPanel;

    [SerializeField] private Animator patientAnimator;
    [SerializeField] private GameObject patient;

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log(ManageActivePatient.patientIndex);

        if (scene.buildIndex != 2)
        {
            return;
        }

        if (curtainAnimator == null)
        {
            GameObject curtainSetup = GameObject.FindGameObjectWithTag("EmergencyDepartment");
            curtainAnimator = curtainSetup.GetComponent<Animator>();
        }
        if (cameraAnimator == null)
        {
            cameraAnimator = GetComponent<Animator>();//script is component of camera
        }
        StartCoroutine(LoadNextPatient());
    }

    IEnumerator LoadNextPatient()
    {
        curtainAnimator.SetBool("PatientActive", false); //close curtain
        yield return new WaitForSeconds(2f);
        if (ManageActivePatient.patientIndex!=0)
        {
            SceneManager.LoadScene(ManageActivePatient.patientIndex + 6, LoadSceneMode.Additive);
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
        curtainAnimator.SetBool("PatientActive", true); //open curtain
        yield return new WaitForSeconds(0.5f);
        cameraAnimator.enabled = true;//zoom into room
    }
    

    IEnumerator ShowExamBts(float delay)
    {
        cameraAnimator.SetBool("ImagingActive", false);
        if (imagingPanel != null && imagingPanel.activeSelf)
        {
            imagingPanel.SetActive(false);
        }
        yield return new WaitForSeconds(delay);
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

}
