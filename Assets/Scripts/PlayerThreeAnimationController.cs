using System.Diagnostics;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

public class PlayerThreeAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private Camera mainCamera;
    private Animator cameraAnimator;

    [Header("Base Exam Buttons")]
    [SerializeField] private GameObject gaitBt;
    [SerializeField] private GameObject fNBt;
    [SerializeField] private GameObject chknBt;
    [SerializeField] private GameObject faceBt;

    [SerializeField] private float uIDelay;

    [Header("FingerNose Buttons")]
    [SerializeField] private GameObject rightFNBt;
    [SerializeField] private GameObject leftFNBt;

    [Header("Face Exam Buttons")]
    [SerializeField] private GameObject smileBt;
    [SerializeField] private GameObject browBt;
    [SerializeField] private GameObject cheekBt;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
        cameraAnimator = mainCamera.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        /*else
        {
            gaitBt.SetActive(false);
            fNBt.SetActive(false);
            chknBt.SetActive(false);
        }*/
        //UnityEngine.Debug.Log(animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
    }

    public void PtThreeGaitExam(float delay)
    {
        gaitBt.SetActive(false);
        fNBt.SetActive(false);
        chknBt.SetActive(false);
        faceBt.SetActive(false);
        //animator.ResetTrigger("Idle");
        StartCoroutine(CameraAnimGo());
        StartCoroutine(PtThreeGait(delay));

    }

    public void AddCameraAnimation(string animationName)
    {
        mainCamera.GetComponent<Animator>().enabled = true;
        cameraAnimator.Play(animationName);
    }

    private IEnumerator CameraAnimGo()
    {
        yield return new WaitForSeconds(uIDelay);
        UnityEngine.Debug.Log("peepee");
        if (cameraAnimator.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
            {
                gaitBt.SetActive(true);
                fNBt.SetActive(true);
                chknBt.SetActive(true);
            
                UnityEngine.Debug.Log("poopoo");
            }        
    }

    IEnumerator PtThreeGait(float delay)
    {
        animator.Play("PatientThreeWalkAnim");
        yield return new WaitForSeconds(1f);
        StartCoroutine(PtThreeIdleReturn(delay));
    }

    public void PtThreeUpperLimb(float delay)
    {
        gaitBt.SetActive(false);
        fNBt.SetActive(false);
        chknBt.SetActive(false);
        faceBt.SetActive(false);

        StartCoroutine(PtThreeUpperLimbAnim(delay));
    }

    IEnumerator PtThreeUpperLimbAnim(float delay)
    {
        animator.Play("PatientThreeChickenWingAnim");
        yield return new WaitForSeconds(1f);
        StartCoroutine(PtThreeIdleReturn(delay));
    }

    public void PtThreeCoord(float delay)
    {
        gaitBt.SetActive(false);
        fNBt.SetActive(false);
        chknBt.SetActive(false);
        faceBt.SetActive(false);
        leftFNBt.SetActive(false);

        rightFNBt.SetActive(true);

        StartCoroutine(PtThreeRightCoordAnim(delay));
    }

    IEnumerator PtThreeRightCoordAnim(float delay)
    {
        
        animator.Play("PatientThreeFingerToNoseLeftAnim1");
        yield return new WaitForSeconds(5f);

        leftFNBt.SetActive(true);

    }

    public void PtThreeCoord2(float delay)
    {
        rightFNBt.SetActive(false);
        
        StartCoroutine(PtThreeLeftCoordAnim(delay));
    }

    IEnumerator PtThreeLeftCoordAnim(float delay)
    {
        animator.Play("PatientThreeFingerToNoseRightAnim");
        yield return new WaitForSeconds(2f);

        StartCoroutine(PtThreeIdleReturn(delay));
    }

    public void FaceExam(float delay)
    {
        StartCoroutine(FaceExamState(delay));
    }

    IEnumerator FaceExamState(float delay)
    {
        yield return new WaitForSeconds(delay);

        smileBt.SetActive(true);
        cheekBt.SetActive(true);
        browBt.SetActive(true);

        yield return null;
    }

    public void PtThreeReturnState(float delay)
    {
        StartCoroutine(PtThreeIdleReturn(delay));
    }

    IEnumerator PtThreeIdleReturn(float delay)
    {
        yield return new WaitForSeconds(delay);

        gaitBt.SetActive(true);
        fNBt.SetActive(true);
        chknBt.SetActive(true);
        faceBt.SetActive(true);
    }

}
