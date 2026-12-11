using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;

public class ManageStrokeScene : MonoBehaviour
{
    public Material[] ptMaterials = new Material[3];
    [SerializeField] GameObject[] patientAssets;
    [SerializeField] private GameObject patientBed;
    [SerializeField] private GameObject[] nextBts; //0 = nextpt; 1 = feedback
    private Animator cameraAnimator; //script assigned to Camera

    private Sprite[] nextBtSprite; //jay put this here to get the console to stop yelling at him
    [SerializeField] private GameObject nextPatientBt; //jay put this here to get the console to stop yelling at hi

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        patientBed.GetComponent<MiscAnimationEvents>().strokeAlerted = false;
    }
    
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex != 3)
        {
            return;
        }

        cameraAnimator = GetComponent<Animator>(); //specific scene mgmt script on Camera
        cameraAnimator.enabled = true;

        foreach (GameObject bt in nextBts)
        {
            bt.SetActive(false);
        }

        StartCoroutine(StrokeSequence());
    }

    private IEnumerator StrokeSequence()
    {
        foreach (GameObject asset in patientAssets)
        {
            asset.GetComponent<SkinnedMeshRenderer>().sharedMaterial = ptMaterials[ScoreTracker.patientIndex - 1];
        }
        patientBed.GetComponent<Animator>().SetTrigger("StrokeTrigger");
        cameraAnimator.SetTrigger("MoveCamera");
        yield return new WaitUntil(() => patientBed.GetComponent<MiscAnimationEvents>().strokeAlerted == true);
        ManageMainUIButtons.ShowIndexedBt(nextBts);
    }

}