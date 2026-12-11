using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;

public class ManageStrokeScene : MonoBehaviour
{
    public Material[] ptAppearance = new Material[3];
    //private Material ptMaterial;
    [SerializeField] GameObject[] patientAsset;
    [SerializeField] private GameObject patientBed;
    [SerializeField] private GameObject nextBt;

    private Sprite[] nextBtSprite; //jay put this here to get the console to stop yelling at him
    [SerializeField] private GameObject nextPatientBt; //jay put this here to get the console to stop yelling at hi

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
        if (scene.buildIndex != 3)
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
        //yield return null; //jay had to hide this because error

        StartCoroutine(PatientAppearance());
    }

    private IEnumerator PatientAppearance()
    {
        patientAsset = GameObject.FindGameObjectsWithTag("Patient");
        foreach (GameObject patient in patientAsset)
        {
            patient.GetComponent<SkinnedMeshRenderer>().sharedMaterial = ptAppearance[ScoreTracker.patientIndex - 1];
            Debug.Log("ptAppearance: " + ptAppearance[ScoreTracker.patientIndex - 1]);
        }

        yield return StartCoroutine(BedDownHallway(2f));
    }
    private IEnumerator BedDownHallway(float delay)
    {
        Animator strokeAnimator = patientBed.GetComponent<Animator>();
        Animator cameraAnimator = GetComponent<Animator>();
        strokeAnimator.SetTrigger("StrokeTrigger");
        yield return new WaitForSeconds(delay);
        cameraAnimator.SetTrigger("MoveCamera");
        nextPatientBt.SetActive(true);
    }

}

        /*for (int i = 0; i < patientAsset.Length; i ++)
        {
            patientAsset[i].GetComponent<SkinnedMeshRenderer>().sharedMaterial = ptAppearance[ManageActivePatient.patientIndex - 1];
            Debug.Log("ptAppearance: " + ptAppearance[ManageActivePatient.patientIndex - 1]);
        }*/
