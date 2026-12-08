using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DisableUICamera : MonoBehaviour
//for UIStethoscope render texture camera
{
    public bool needsUpdate = true;
    public List<Camera> UICameras = new List<Camera>();

    private void Start()
    {
        if (needsUpdate)
        {
            foreach (Camera c in UICameras)
            {
                c.enabled = true;
                // Render one frame
                c.Render();
                c.enabled = false;
            }
            needsUpdate = false;
        }
    }
}
