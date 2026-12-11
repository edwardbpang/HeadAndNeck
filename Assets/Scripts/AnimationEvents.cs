using UnityEngine;
using UnityEngine.EventSystems;

public class AnimationEvents : MonoBehaviour
{
    public int slidingDoorsOpen = 1; //0 = true, 1 = false
    public int strokeAlerted = 1; //0 no stroke; 1 bed start wheeling; 2 show button
    public int patientAtDoor = 1;

    public void SlidingDoorsOpened()
    {
        slidingDoorsOpen = 0;
    }

    public void SlidingDoorsClosed()
    {
        slidingDoorsOpen = 1;
    }

    public void StrokeBedInMotion()
    {
        strokeAlerted = 1;
    }
    public void StrokeAlerted()
    {
        strokeAlerted = 2;
    }

    public void OnCurtainOpen()
    {
        CurtainManager.curtainsOpen = 0;//true; signifies not closed fully yet
    }

    public void OnCurtainClose()
    {
        CurtainManager.curtainsOpen = 1; //false; signifies not open fully yet
    }

    public void OnAtDoor()
    {
        patientAtDoor = 0;
    }

    public void OnOutDoor()
    {
        patientAtDoor = 1;
    }
    
}
