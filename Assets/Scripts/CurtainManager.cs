using UnityEngine;
using System.Collections;

public class CurtainManager : MonoBehaviour
{
    public static GameObject curtainSetup;
    public static Animator curtainAnimator;
    public static int curtainsOpen = 0; //0 = false, 1 = true

    void Start()
    {
        FindCurtains();
        Debug.Log(curtainSetup.name);
    }

    public static void FindCurtains()
    {
        if (curtainSetup == null)
        {
            curtainSetup = GameObject.FindGameObjectWithTag("EmergencyDepartment");
            curtainAnimator = curtainSetup.GetComponent<Animator>();
        }
    }

    public static void OpenCurtains()
    {
        FindCurtains();
        curtainsOpen = 0; //signifies not open yet
        curtainAnimator.Play("CurtainOpen", -1, 0f);
    }

    public static void CloseCurtains()
    {
        FindCurtains();
        curtainsOpen = 1; //signifies not closed yet
        curtainAnimator.Play("CurtainClose", -1, 0f);
    }

    public void OnCurtainOpen()
    {
        curtainsOpen = 1;
    }

    public void OnCurtainClose()
    {
        curtainsOpen = 0;
    }


}
