using UnityEngine;

public class ScoreTracker : MonoBehaviour
{
    public static int patientIndex = 0;

    public static bool[] userResponse = new bool[3] {false, false, false};


    public static void StrokeCalled()
    {
        userResponse[ManageActivePatient.patientIndex - 1] = true;
    }

    public static void StrokeNotCalled()
    {
        userResponse[ManageActivePatient.patientIndex - 1] = false;
    }

    public static void ResetScore()
    {
        patientIndex = 0;
        userResponse = new bool[3] { false, false, false };
    }

}
