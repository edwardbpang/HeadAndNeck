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
    [SerializeField] private GameObject goToFeedbackBt;
    [SerializeField] private GameObject slidingDoors;
    [SerializeField] private GameObject curtainSetup;
    private Animator cameraAnimator;
    public Animator curtainAnimator;

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        GameObject curtainSetup = GameObject.FindGameObjectWithTag("EmergencyDepartment");
        curtainAnimator = curtainSetup.GetComponent<Animator>();
        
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
        /*if (ManageActivePatient.patientIndex == 3)
        {
            //nextPatientBt.GetComponentInChildren<TextMeshProUGUI>().text = "Go to Feedback";
            //NEED ANOTHER UI SPRITE INSTEAD
            nextPatientBt.SetActive(false);
            goToFeedbackBt.SetActive(true);

        }*/

        if (curtainSetup == null)
        {
            curtainSetup = GameObject.FindGameObjectWithTag("EmergencyDepartment");
        }
        curtainAnimator = curtainSetup.GetComponent<Animator>();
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
        curtainAnimator.SetBool("PatientActive", true); //open curtain
        yield return StartCoroutine(GoHomeCoroutine());
    }

    private IEnumerator GoHomeCoroutine()
    {
        Debug.Log("Coroutine active");
        yield return new WaitForSeconds(0.5f);
        cameraAnimator.enabled = true;//zoom into room
        yield return new WaitForSeconds(2f);
        Animator goHomeAnimator = patient.GetComponent<Animator>();//patient leaving animation and ED doors
        cameraAnimator.SetBool("TurnCamera", true);
        goHomeAnimator.SetTrigger("GoHomeTrigger");
        yield return new WaitForSeconds(4f); //wait for doors to open before patient leaves
        Animator slidingDoorsAnimator = slidingDoors.GetComponent<Animator>();
        slidingDoorsAnimator.SetTrigger("SlidingDoors");//open doors for patient to leave
        yield return new WaitForSeconds(3f);
        slidingDoorsAnimator.SetTrigger("SlidingDoors");//close doors after patient leaves
        nextPatientBt.SetActive(true);
        
    }

}