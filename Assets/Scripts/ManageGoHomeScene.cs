using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using UnityEngine.UI;

public class ManageGoHomeScene : MonoBehaviour
{
    [SerializeField] GameObject[] patientPrefabs;
    [SerializeField] private GameObject slidingDoors;
    [SerializeField] private GameObject[] nextBts; //0 = nextpt; 1 = feedback
    private Animator cameraAnimator; //script assigned to Camera
    private Vector3 toDoor = new Vector3(0f,0f,8f);
    private Vector3 outDoor = new Vector3(0f,0f,4f);
    private GameObject indexedPatient;

    private Sprite[] nextBtSprite; //jay put this here to get the console to stop yelling at him
    [SerializeField] private GameObject nextPatientBt;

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

        cameraAnimator = GetComponent<Animator>(); //specific scene mgmt script on Camera
        cameraAnimator.enabled = false;

        foreach (GameObject patient in patientPrefabs)//disable all patients
        {
            patient.SetActive(false);
        }

        foreach (GameObject bt in nextBts)//disable nextBts
        {
            bt.SetActive(false);
        }

        indexedPatient = patientPrefabs[ScoreTracker.patientIndex - 1];
        StartCoroutine(GoHomeSequence(indexedPatient));
    }
    
    private IEnumerator GoHomeSequence(GameObject patient)
    {
        CurtainManager.CloseCurtains();
        yield return new WaitUntil(() => CurtainManager.curtainsOpen == false);//curtain fully closed

        patient.SetActive(true);
        yield return null; //wait a frame

        CurtainManager.OpenCurtains();
        yield return new WaitUntil(() => CurtainManager.curtainsOpen == true);//curtain fully open

        cameraAnimator.enabled = true;//zoom into room
        yield return new WaitForSeconds(2f);
        cameraAnimator.SetBool("TurnCamera", true);

        yield return StartCoroutine(TranslatePatient(toDoor));

        Animator slidingDoorsAnimator = slidingDoors.GetComponent<Animator>();
        slidingDoorsAnimator.SetTrigger("OpenSesame");
        yield return new WaitUntil(() => slidingDoors.GetComponent<MiscAnimationEvents>().slidingDoorsOpen == true);
        yield return StartCoroutine(TranslatePatient(outDoor));
        slidingDoorsAnimator.SetTrigger("CloseWalnut");
        yield return new WaitUntil(() => slidingDoors.GetComponent<MiscAnimationEvents>().slidingDoorsOpen == false);
        ManageMainUIButtons.ShowIndexedBt(nextBts);
    }

  

    private IEnumerator TranslatePatient(Vector3 path)
    {
        indexedPatient.transform.Translate(path);
        yield return null;
    }

}