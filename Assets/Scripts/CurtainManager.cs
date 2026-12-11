using UnityEngine;
using System.Collections;

public class CurtainManager : MonoBehaviour
{
    public static GameObject curtainSetup;
    public static Animator curtainAnimator;
    public static bool curtainsOpen = false;

    void Start()
    {
        FindCurtains();
        Debug.Log(curtainSetup.name);
    }

    public static void FindCurtains()
    {
        if (curtainSetup == null || curtainAnimator == null)
        {
            curtainSetup = GameObject.FindGameObjectWithTag("EmergencyDepartment");
            curtainAnimator = curtainSetup.GetComponent<Animator>();
        }
    }

    public static void OpenCurtains()
    {
        FindCurtains();
        curtainsOpen = false; //signifies not open yet
        curtainAnimator.Play("CurtainOpen");
    }

    public static void CloseCurtains()
    {
        FindCurtains();
        curtainsOpen = true; //signifies not closed yet
        curtainAnimator.Play("ClosedCurtain");
    }

    public void OnCurtainOpen()
    {
        curtainsOpen = true;
    }

    public void OnCurtainClose()
    {
        curtainsOpen = false;
    }


}
