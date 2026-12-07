using System.Diagnostics;
using UnityEngine;

public class PlayerThreeAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Animator cameraAnimator;

    [SerializeField] private GameObject gaitBt;
    [SerializeField] private GameObject fNBt;
    [SerializeField] private GameObject chknBt;

    public bool isClicked = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
        cameraAnimator = mainCamera.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (cameraAnimator.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
        {
            gaitBt.SetActive(isClicked);
            fNBt.SetActive(isClicked);
            chknBt.SetActive(isClicked);

            UnityEngine.Debug.Log("peepeepoopoo");
        }
        /*else
        {
            gaitBt.SetActive(false);
            fNBt.SetActive(false);
            chknBt.SetActive(false);
        }*/

        UnityEngine.Debug.Log(animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
    }

    public void PlayExamAnimations(string exam, bool)
    {
        animator.Play(exam);
        //animator.ResetTrigger("Idle");
        
    }

    public void AddCameraAnimation(string animationName)
    {
        mainCamera.GetComponent<Animator>().enabled = true;
        cameraAnimator.Play(animationName);
    }

}
