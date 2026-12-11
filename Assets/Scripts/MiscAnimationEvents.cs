using UnityEngine;
using UnityEngine.EventSystems;

public class MiscAnimationEvents : MonoBehaviour
{
    public bool slidingDoorsOpen = false;
    public bool strokeAlerted = false;

    public void SlidingDoorsOpened()
    {
        slidingDoorsOpen = true;
    }

    public void SlidingDoorsClosed()
    {
        slidingDoorsOpen = false;
    }

    public void StrokeAlerted()
    {
        strokeAlerted = true;
    }
    
}
