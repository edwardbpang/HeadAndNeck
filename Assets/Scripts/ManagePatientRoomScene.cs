using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class ManagePatientRoomScene : MonoBehaviour
{
    private Animator curtainAnimator;
    private Animator cameraAnimator;
    public GameObject physicalExamPanel;
    public GameObject imagingPanel;
    public GameObject mainUIPanel;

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
        StartCoroutine(ShowExamBts(3f));//until end of LoadNextPatient

        Debug.Log("CRend");
    }

    IEnumerator LoadNextPatient()
    {
        curtainAnimator.SetBool("PatientActive", false); //close curtain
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
   
        yield return new WaitForSeconds(1f);

        curtainAnimator.SetBool("PatientActive", true); //open curtain
        yield return new WaitForSeconds(0.5f);

        cameraAnimator.enabled = true;//zoom into room
    }

    IEnumerator HPISpeechUI()
    {
        yield break;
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
    }

    public void FurtherTests()
    {
        StartCoroutine(ImagingSequence());
    }

    IEnumerator ImagingSequence()
    {
        physicalExamPanel.SetActive(false);
        mainUIPanel.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        cameraAnimator.SetBool("ImagingActive", true);
        yield return new WaitForSeconds(1.5f);
        imagingPanel.SetActive(true);
    }

    public void BackToPhysicalExam()
    {
        StartCoroutine(ShowExamBts(2f));
    }

}
