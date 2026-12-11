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
        var cm = new CurtainManager(); //unity holding a gun to my head to put these ugly ass bows on top of your methods, sorry queen </3
        if (cm.curtainSetup == null || cm.curtainAnimator == null) //they also made me put the "cm" before each one as well
        {
            cm.curtainSetup = GameObject.FindGameObjectWithTag("EmergencyDepartment");
            cm.curtainAnimator = cm.curtainSetup.GetComponent<Animator>();
        }
    }

    public static void OpenCurtains()
    {
        var cm = new CurtainManager(); //jay addition
        FindCurtains();
        curtainsOpen = false; //signifies not open yet
        cm.curtainAnimator.Play("CurtainOpen");
    }

    public static void CloseCurtains()
    {
        var cm = new CurtainManager();
        FindCurtains();
        curtainsOpen = true; //signifies not closed yet
        cm.curtainAnimator.Play("CurtainClose");
    }

    public static void OnCurtainOpen()
    {
        curtainsOpen = true;
    }

    public static void OnCurtainClose()
    {
        curtainsOpen = false;
    }


}
