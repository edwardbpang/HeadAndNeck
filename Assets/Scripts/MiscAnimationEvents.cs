using UnityEngine;

public class MiscAnimationEvents : MonoBehaviour
{
    public bool slidingDoorsOpen = false;
    public bool patientAtDoor = false;

    public void PatientAtDoor()
    {
        patientAtDoor = true;
    }

    public void PatientOutDoor()
    {
        patientAtDoor = false;
    }

    public void SlidingDoorsOpened()
    {
        slidingDoorsOpen = true;
    }

    public void SlidingDoorsClosed()
    {
        slidingDoorsOpen = false;
    }
}
