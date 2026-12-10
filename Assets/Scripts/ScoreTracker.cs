using UnityEngine;

public class ScoreTracker : MonoBehaviour
{
    public static bool[] userResponse = new bool[3] {false, false, false};


    public void StrokeCalled()
    {
        userResponse[ManageActivePatient.patientIndex - 1] = true;
    }

    public void StrokeNotCalled()
    {
        userResponse[ManageActivePatient.patientIndex - 1] = false;
    }

    public void ResetScore()
    {
        ManageActivePatient.patientIndex = 0;
        userResponse = new bool[3] { false, false, false };
    }

}
