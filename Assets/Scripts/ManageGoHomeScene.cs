using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class ManageGoHomeScene : MonoBehaviour
{
    [SerializeField] GameObject[] patientAsset;
    [SerializeField] private GameObject slidingDoors;
    [SerializeField] private GameObject nextBt;
    private Animator cameraAnimator; //script assigned to Camera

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

        if (ScoreTracker.patientIndex == 3)
        {
            nextBt.GetComponent<Image>().sprite = nextBtSprite[1];
        }
        else
        {
            nextBt.GetComponent<Image>().sprite = nextBtSprite[0];
        }
        nextBt.SetActive(false);

        cameraAnimator = GetComponent<Animator>(); //specific scene mgmt script on Camera

        foreach (GameObject patient in patientAsset)//disable all patients
        {
            patient.SetActive(false);
        }

        StartCoroutine(GoHomeSequence(patientAsset[ScoreTracker.patientIndex - 1]));
    }
    
    private IEnumerator GoHomeSequence(GameObject patient)
    {
        CurtainManager.CloseCurtains();
        yield return new WaitUntil(() => CurtainManager.curtainsOpen == false);//curtain fully closed

        patient.SetActive(true);
        yield return null; //wait a frame


    }

    
    private IEnumerator PatientExitDoors(GameObject patient)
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