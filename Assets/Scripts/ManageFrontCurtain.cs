using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class ManageFrontCurtain : MonoBehaviour
{
    Coroutine loadNextPatient;
    private Animator curtainAnimator;


    public void CurtainTransition()
    {
        Debug.Log(ManageActivePatient.patientIndex);

        loadNextPatient = StartCoroutine(LoadNextPatient(3));
    }

    IEnumerator LoadNextPatient(float seconds)
    {
        GameObject curtainSetup = GameObject.FindGameObjectWithTag("EmergencyDepartment");
        curtainAnimator = curtainSetup.GetComponent<Animator>();
        curtainAnimator.SetBool("PatientActive", false); //close curtain
        SceneManager.UnloadSceneAsync(~2);
        Debug.Log("CRactive");
        if (ManageActivePatient.patientIndex!=0)
        {
            SceneManager.LoadScene(ManageActivePatient.patientIndex + 6, LoadSceneMode.Additive);
            Debug.Log("CRactiveeee");
        }

        yield return new WaitForSeconds(seconds);
        curtainAnimator.SetBool("PatientActive", true); //open curtain

        
    }
}
