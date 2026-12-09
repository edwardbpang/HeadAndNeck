using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class ManagePatientScene : MonoBehaviour
{
    Coroutine loadNextPatient;
    private Animator curtainAnimator;
    [SerializeField] private GameObject curtainSetup;
    Coroutine curtainSequence;

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex != 2)
        {
            return;
        }
        Debug.Log(ManageActivePatient.patientIndex);
        //SceneManager.UnloadSceneAsync(~2);
        if (curtainSetup == null)
        {
            curtainSetup = GameObject.FindGameObjectWithTag("EmergencyDepartment");
        }
        StartCoroutine(LoadNextPatient(2f));
        Debug.Log("CRend");
    }

    IEnumerator LoadNextPatient(float delay)
    {
        //GameObject curtainSetup = GameObject.FindGameObjectWithTag("EmergencyDepartment");
        curtainAnimator = curtainSetup.GetComponent<Animator>();
        curtainAnimator.SetBool("PatientActive", false); //close curtain
        if (ManageActivePatient.patientIndex!=0)
        {
            SceneManager.LoadScene(ManageActivePatient.patientIndex + 6, LoadSceneMode.Additive);
            Debug.Log("CRactive");
        }
        yield return new WaitForSeconds(delay);
        curtainAnimator.SetBool("PatientActive", true); //open curtain
    }
}
