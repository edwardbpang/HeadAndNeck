using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class ManageStrokeScene : MonoBehaviour
{
    public Material[] ptMaterials = new Material[3];
    [SerializeField] GameObject[] patientAssets;
    [SerializeField] private GameObject patientBed;
    private ManageMainUIButtons manageMainUIButtons;
    private Animator cameraAnimator; //script assigned to Camera

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        manageMainUIButtons = GetComponent<ManageMainUIButtons>();
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        patientBed.GetComponent<AnimationEvents>().strokeAlerted = 0;
    }
    
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex != 3)
        {
            return;
        }

        cameraAnimator = GetComponent<Animator>(); //specific scene mgmt script on Camera
        cameraAnimator.enabled = true;

        manageMainUIButtons.HideNextBts();
        StartCoroutine(StrokeSequence());
    }

    private IEnumerator StrokeSequence()
    {
        foreach (GameObject asset in patientAssets)
        {
            asset.GetComponent<SkinnedMeshRenderer>().sharedMaterial = ptMaterials[ScoreTracker.patientIndex - 1];
        }
        patientBed.GetComponent<Animator>().SetTrigger("StrokeTrigger");
        yield return new WaitUntil(() => patientBed.GetComponent<AnimationEvents>().strokeAlerted == 1);
        cameraAnimator.SetTrigger("MoveCamera");
        yield return new WaitUntil(() => patientBed.GetComponent<AnimationEvents>().strokeAlerted == 2);
        manageMainUIButtons.ShowIndexedBt();
    }

}