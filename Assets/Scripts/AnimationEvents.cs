using UnityEngine;
using UnityEngine.EventSystems;

public class AnimationEvents : MonoBehaviour
{
    //game wide events
    public static int gameStarted = 0; //0 home screen; 1 start pressed; 2 title sequence ended
    //scene specific events
    public int cameraOnPatient = 0;
    public int cameraOnMonitor = 0;
    public int slidingDoorsOpen = 0; //0 = false, 1 = true
    public int strokeAlerted = 0; //0 no stroke; 1 bed start wheeling; 2 show button
    public int patientAtDoor = 0;

    public void StartTitleSequence()
    {
        gameStarted = 1;
    }

    public void EndTitleSequence()
    {
        gameStarted = 2;
    }

    public void OnCurtainOpen()
    {
        CurtainManager.curtainsOpen = 1;//true; signifies not closed fully yet
    }

    public void OnCurtainClose()
    {
        CurtainManager.curtainsOpen = 0; //false; signifies not open fully yet
    }

    //Scene 2
    public void OnPatientCamera() //for physical exam UI
    {
        cameraOnPatient = 1;
        cameraOnMonitor = 0;
    }

    public void OnMonitorCamera() //MainCameraImagingMonitor
    {
        cameraOnMonitor = 1;
        cameraOnPatient = 0;
    }

    //Scene 3
    public void StrokeBedInMotion()
    {
        strokeAlerted = 1;
    }
    public void StrokeAlerted()
    {
        strokeAlerted = 2;
    }

    //Scene 4
    public void SlidingDoorsOpened()
    {
        slidingDoorsOpen = 1;
    }

    public void SlidingDoorsClosed()
    {
        slidingDoorsOpen = 0;
    }

    public void OnAtDoor()
    {
        patientAtDoor = 1;
    }

    public void OnOutDoor()
    {
        patientAtDoor = 0;
    }
    
    //
    void OnDisable()
    {
        slidingDoorsOpen = 0;
        strokeAlerted = 0;
        patientAtDoor = 0; 
        cameraOnPatient = 0;
        cameraOnMonitor = 0;

    }
}
