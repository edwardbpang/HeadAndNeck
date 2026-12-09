using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class ManageGoHomeScene : MonoBehaviour
{
    [SerializeField] GameObject[] patientAsset;
    public GameObject patient;
    private Coroutine goHomeSequence;
    [SerializeField] private GameObject nextPatientBt;
    [SerializeField] private GameObject slidingDoors;
    private Animator cameraAnimator;

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex != 4)
        {
            return;
        }
        nextPatientBt.SetActive(false);
        if (ManageActivePatient.patientIndex == 3)
        {
            nextPatientBt.GetComponentInChildren<TextMeshProUGUI>().text = "Go to Feedback";
        }
        cameraAnimator = GetComponent<Animator>(); //script assigned to Camera
        foreach (GameObject patient in patientAsset)
        {
            patient.SetActive(false);
        }
        StartCoroutine(PatientAppearance());
    }
    
    private IEnumerator PatientAppearance()
    {
        Debug.Log(ManageActivePatient.patientIndex);
        if (patient == null)
        {
            patient = patientAsset[ManageActivePatient.patientIndex - 1];
            patient.SetActive(true);
        }
        yield return StartCoroutine(GoHomeCoroutine());
    }

    private IEnumerator GoHomeCoroutine()
    {
        Debug.Log("Coroutine active");
        cameraAnimator.enabled = true;
        yield return new WaitForSeconds(2f);
        Animator goHomeAnimator = patient.GetComponent<Animator>();//patient leaving animation and ED doors
        cameraAnimator.SetBool("TurnCamera", true);
        goHomeAnimator.SetTrigger("GoHomeTrigger");
        yield return new WaitForSeconds(5f); //wait for doors to open before patient leaves
        Animator slidingDoorsAnimator = slidingDoors.GetComponent<Animator>();
        slidingDoorsAnimator.SetTrigger("SlidingDoors");//open doors for patient to leave
        //yield return new WaitForSeconds(2f);
        //goHomeAnimator.SetTrigger("ExitEDTrigger");//patient leaves ED
        yield return new WaitForSeconds(3f);
        slidingDoorsAnimator.SetTrigger("SlidingDoors");//close doors after patient leaves
        nextPatientBt.SetActive(true);
        
    }

}