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

    [Header("C. EX UI Elements")]
    [SerializeField] private GameObject gaitBt;
    [SerializeField] private GameObject fNBt;
    [SerializeField] private GameObject chknBt;

    [SerializeField] private float uIDelay;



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

        UnityEngine.Debug.Log(animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
    }

    public void PlayExamAnimations(string exam)
    {
        animator.Play(exam);
        //animator.ResetTrigger("Idle");
        StartCoroutine(CameraAnimGo());

        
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

}
