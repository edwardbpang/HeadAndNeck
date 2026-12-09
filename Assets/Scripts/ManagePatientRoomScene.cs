using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class ManagePatientRoomScene : MonoBehaviour
{
    Coroutine loadNextPatient;
    private Animator curtainAnimator;
    private Animator cameraAnimator;
    [SerializeField] private GameObject curtainSetup;
    Coroutine curtainSequence;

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

        cameraAnimator = GetComponent<Animator>();

        if (curtainSetup == null)
        {
            curtainSetup = GameObject.FindGameObjectWithTag("EmergencyDepartment");
        }
        StartCoroutine(LoadNextPatient(2f));
        Debug.Log("CRend");
    }

    IEnumerator LoadNextPatient(float delay)
    {
        GameObject curtainSetup = GameObject.FindGameObjectWithTag("EmergencyDepartment");
        curtainAnimator = curtainSetup.GetComponent<Animator>();
        curtainAnimator.SetBool("PatientActive", false); //close curtain
        if (ManageActivePatient.patientIndex!=0)
        {
            SceneManager.LoadScene(ManageActivePatient.patientIndex + 6, LoadSceneMode.Additive);
            Debug.Log("CRactive");
        }
        yield return new WaitForSeconds(delay);
        curtainAnimator.SetBool("PatientActive", true); //open curtain
        yield return new WaitForSeconds(0.5f);
        cameraAnimator.enabled = true;//zoom into room
    }

    IEnumerator HPISpeechUI()
    {
        yield break;
    }
}
