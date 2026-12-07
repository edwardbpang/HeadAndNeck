using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;

public class ManageStrokeScene : MonoBehaviour
{
    public Material[] ptAppearance = new Material[3];
    //private Material ptMaterial;
    [SerializeField] GameObject[] patientAsset;
    Coroutine bedDownHallway;
    [SerializeField] new private Camera camera;
    [SerializeField] private GameObject nextPatientBt;

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("yo fam");
        nextPatientBt.SetActive(false);
        for (int i = 0; i < patientAsset.Length; i ++)
        {
            patientAsset[i].GetComponent<SkinnedMeshRenderer>().sharedMaterial = ptAppearance[ManageActivePatient.patientIndex - 1];
            Debug.Log("yo family");
        }
        StartCoroutine(BedDownHallway());
    }

    IEnumerator BedDownHallway()
    {
        Animator strokeAnimator = GetComponent<Animator>();
        Animator cameraAnimator = camera.GetComponent<Animator>();
        strokeAnimator.SetTrigger("SceneLoaded");
        yield return new WaitForSeconds(1);
        cameraAnimator.SetTrigger("SceneLoaded");
        nextPatientBt.SetActive(true);
        
    }

}
