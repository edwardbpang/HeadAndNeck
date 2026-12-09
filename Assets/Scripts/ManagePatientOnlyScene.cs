using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class ManagePatientOnlyScene : MonoBehaviour
{
    [SerializeField] private GameObject physicalExamPanel;
    
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (physicalExamPanel == null)
        {
            physicalExamPanel = GameObject.FindGameObjectWithTag("PhysicalExamUI");
        }
        physicalExamPanel.SetActive(false);
        StartCoroutine(ShowExamBts(2.5f));
    }

    IEnumerator ShowExamBts(float delay)
    {
        yield return new WaitForSeconds(4f);//until end of LoadNextPatient
        physicalExamPanel.SetActive(true);
    }

}
