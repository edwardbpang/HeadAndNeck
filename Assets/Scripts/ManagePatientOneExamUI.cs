using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using System.Numerics;
using System.Dynamic;

public class ManagePatientOneExamUI : MonoBehaviour
{
    [SerializeField] private GameObject emptyParent; //jay addition
    [SerializeField] private Animator patientAnimator;
    [SerializeField] private GameObject[] examPanel; //0 is main exam panel, 1 is physical exam panel, 2 is facial exam panel

    [SerializeField] private GameObject[] extremityPanel; //0 is arm, 1 is leg
    private int extremityIndex = 0;
    //private int examPanelIndex = 0;
    private GameObject mainCamera;
    private Animator cameraAnimator;

    //translating pt for gait 


    void OnEnable()
    {
        mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        cameraAnimator = mainCamera.GetComponent<Animator>();
    }


    public void GaitExam(float delay)
    {
        examPanel[0].SetActive(false);
        StartCoroutine(GaitActive());
        StartCoroutine(BackToMainExam(delay)); //jay struggling here
        //Invoke("BackToMainExamInvocation", 12.0f);
    }


    IEnumerator GaitActive()
    {
        patientAnimator.SetBool("GaitExam", true);
        yield return new WaitForSeconds(1f);
        patientAnimator.SetBool("WalkActive", true);
        
        //yield return new WaitForSeconds(6f);

        UnityEngine.Vector3 initialPosition = emptyParent.transform.position;
        UnityEngine.Vector3 targetPosition = new UnityEngine.Vector3 (2f, 0f, 0f);
        UnityEngine.Vector3 displacement = initialPosition + targetPosition;

        //emptyParent.transform.position = UnityEngine.Vector3.Lerp(emptyParent.transform.position, displacement, Time.deltaTime * 0.1);

        yield return new WaitForSeconds(5f);

        float timeElapsed = 0;
        float lerpDuration = 3;

        while (timeElapsed < lerpDuration)
        {
            emptyParent.transform.position = UnityEngine.Vector3.Lerp(emptyParent.transform.position, displacement, timeElapsed / lerpDuration);
            timeElapsed += Time.deltaTime;
            
            yield return null;
        }
    }

    public void PhysicalExam(float delay)
    {
        examPanel[0].SetActive(false);
        examPanel[2].SetActive(false);
        foreach (GameObject panel in extremityPanel)
        {
            panel.SetActive(false);
        }
        StartCoroutine(SittingExam(delay));
    }

    IEnumerator SittingExam(float delay)
    {
        patientAnimator.SetBool("SittingExam", true);
        patientAnimator.SetBool("ArmExam", false);
        patientAnimator.SetBool("LegExam", false);
        yield return new WaitForSeconds(delay);
        examPanel[1].SetActive(true);///
    }

    public void FacialExam()
    {
        examPanel[0].SetActive(false);
        examPanel[1].SetActive(false);
        StartCoroutine(ExamineFace());
    }

    IEnumerator ExamineFace()
    {
        cameraAnimator.SetBool("FacialExam", true);
        patientAnimator.SetBool("FaceExam", true);
        yield return new WaitForSeconds(2);
        examPanel[2].SetActive(true);
    }

    public void RaiseFurrowBrows()
    {
        StartCoroutine(FaceExamTrigger("BrowsActive"));
    }

    public void PuffCheeks()
    {
        StartCoroutine(FaceExamTrigger("PuffCheeks"));
    }

    public void ShowSmile()
    {
        StartCoroutine(FaceExamTrigger("SmileActive"));
    }

    public void BacktoMain()
    {
        StartCoroutine(BackToMainExam(2f));
    }

    IEnumerator FaceExamTrigger(string trigger)
    {
        examPanel[2].SetActive(false);
        patientAnimator.SetTrigger(trigger);
        yield return new WaitForSeconds(3f);
        examPanel[2].SetActive(true);
    }

    public void ExtremityExam(int index)
    {
        extremityIndex = index;
        patientAnimator.SetBool("FaceExam", false);
        StartCoroutine(ArmLegExam());
    }

    public void ExtremityTrigger(string trigger)
    {
        StartCoroutine(ArmLegTrigger(trigger));
    }

    IEnumerator ArmLegExam()
    {
        if (extremityIndex == 0)
        {
            patientAnimator.SetBool("ArmExam", true);
            patientAnimator.SetBool("LegExam", false);
        }
        if (extremityIndex == 1)
        {
            patientAnimator.SetBool("ArmExam", false);
            patientAnimator.SetBool("LegExam", true);
        }
        patientAnimator.SetBool("FaceExam", false);
        yield return new WaitForSeconds(3f);
        extremityPanel[extremityIndex].SetActive(true);
    }


    IEnumerator ArmLegTrigger(string trigger)
    {
        extremityPanel[extremityIndex].SetActive(false);
        patientAnimator.SetTrigger(trigger);
        yield return new WaitForSeconds(2f);
        extremityPanel[extremityIndex].SetActive(true);
    }
    

    IEnumerator BackToMainExam(float delay)
    {
        yield return new WaitForSeconds(delay);
        patientAnimator.SetBool("GaitExam", false);
        patientAnimator.SetBool("WalkActive", false);
        Debug.Log("ALL BOOLS FALSE NOW");
        patientAnimator.SetBool("SittingExam", false);
        patientAnimator.SetBool("FaceExam", false);
        cameraAnimator.SetBool("FacialExam", false);
        //yield return new WaitForSeconds(delay);
       
        yield return new WaitForSeconds(2f);
        examPanel[0].SetActive(true);///
        examPanel[1].SetActive(false);
        examPanel[2].SetActive(false);
    }

    /*public void BackToMainExamInvocation()
    {
        patientAnimator.SetBool("GaitExam", false);
        patientAnimator.SetBool("WalkActive", false);
        patientAnimator.SetBool("SittingExam", false);
        patientAnimator.SetBool("FaceExam", false);
        cameraAnimator.SetBool("FacialExam", false);
       
        examPanel[0].SetActive(true);///
        examPanel[1].SetActive(false);
        examPanel[2].SetActive(false);
    }*/


}
