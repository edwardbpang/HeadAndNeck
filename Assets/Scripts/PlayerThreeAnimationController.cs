using UnityEngine;

public class PlayerThreeAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayExamAnimations(string exam)
    {
        animator.Play(exam);
        //animator.ResetTrigger("Idle");
    }

}
