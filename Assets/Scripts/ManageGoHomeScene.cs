using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class ManageGoHomeScene : MonoBehaviour
{
    [SerializeField] GameObject[] patientAsset;
    [SerializeField] private GameObject slidingDoors;
    [SerializeField] private GameObject nextBt;
    private Animator cameraAnimator; //script assigned to Camera
    private Vector3 toDoor = new Vector3(0f,0f,8f);
    private Vector3 outDoor = new Vector3(0f,0f,8f);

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
        cameraAnimator.enabled = false;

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

        CurtainManager.OpenCurtains();
        yield return new WaitUntil(() => CurtainManager.curtainsOpen == true);//curtain fully open

        cameraAnimator.enabled = true;//zoom into room
        yield return new WaitForSeconds(2f);
        cameraAnimator.SetBool("TurnCamera", true);

        yield return patient.StartCoroutine(PatientTranslate(toDoor));

        slidingDoorsAnimator = slidingDoors.GetComponent<Animator>();
        slidingDoorsAnimator.SetTrigger("OpenSesame");
        yield return new WaitUntil(() => slidingDoors.GetComponent<MiscAnimationEvents>().slidingDoorsOpen == true);
        yield return patient.StartCoroutine(PatientTranslate(outDoor));
    }

    
    private IEnumerator PatientTranslate(Vector3 path)
    {
        transform.Translate(path);
        yield return null;
    }
    
       /* Debug.Log("Coroutine active");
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
        nextPatientBt.SetActive(true);*/

}