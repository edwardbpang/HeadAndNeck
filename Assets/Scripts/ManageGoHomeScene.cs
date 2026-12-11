using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class ManageGoHomeScene : MonoBehaviour
{
    [SerializeField] GameObject[] patientPrefabs;
    [SerializeField] GameObject patientTransformObj;
    [SerializeField] private GameObject slidingDoors;

    [SerializeField] private GameObject[] nextBts; //0 = nextpt; 1 = feedback
    private ManageMainUIButtons manageMainUIButtons;

    private Animator cameraAnimator; //script assigned to Camera
    private Vector3 toDoor = new Vector3(0f,0f,-8f);
    private Vector3 outDoor = new Vector3(0f,0f,-4f);
    public GameObject indexedPatient;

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
        indexedPatient = patientPrefabs[ScoreTracker.patientIndex - 1];

        foreach (GameObject patient in patientPrefabs)//disable all patients
        {
            patient.SetActive(false);
        }

        foreach (GameObject bt in nextBts)//disable nextBts
        {
            if (bt.activeSelf == true)
            {
                bt.SetActive(false);
            }
        }
        StartCoroutine(GoHomeSequence());
    }
    
    private IEnumerator GoHomeSequence()
    {
        CurtainManager.CloseCurtains();
  
        yield return new WaitUntil(() => CurtainManager.curtainsOpen == 1);//curtain fully closed

        indexedPatient.SetActive(true);//
    
        yield return new WaitForSeconds(1.5f);

        CurtainManager.OpenCurtains();
   
        yield return new WaitUntil(() => CurtainManager.curtainsOpen == 0);//curtain fully open

        cameraAnimator.enabled = true;//zoom into room
       
        yield return new WaitForSeconds(2f);
        cameraAnimator.SetBool("TurnCamera", true);
   
        yield return StartCoroutine(TranslatePatient("GoHomeTranslation")); //patient to door
        yield return new WaitUntil(() => patientTransformObj.GetComponent<AnimationEvents>().patientAtDoor == 0);
        
        Animator slidingDoorsAnimator = slidingDoors.GetComponent<Animator>();
        slidingDoorsAnimator.SetTrigger("OpenSesame");
        yield return new WaitUntil(() => slidingDoors.GetComponent<AnimationEvents>().slidingDoorsOpen == 0);
        yield return new WaitForSeconds(1.5f);

        yield return StartCoroutine(TranslatePatient("GoHomeTranslation2")); //patient exit
        yield return new WaitUntil(() => patientTransformObj.GetComponent<AnimationEvents>().patientAtDoor == 1);

        slidingDoorsAnimator.SetTrigger("CloseWalnut");
        yield return new WaitUntil(() => slidingDoors.GetComponent<AnimationEvents>().slidingDoorsOpen == 1);
        manageMainUIButtons.ShowIndexedBt(nextBts);
    }

  
    private IEnumerator TranslatePatient(string animName)
    {
        patientTransformObj.GetComponent<Animator>().Play(animName, -1, 0f);
        indexedPatient.GetComponent<Animator>().Play("GoHomeWalkInPlaceAnim", -1, 0f);
        yield return null;
    }

}