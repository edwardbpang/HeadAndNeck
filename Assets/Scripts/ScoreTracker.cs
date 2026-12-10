using UnityEngine;

public class ScoreTracker : MonoBehaviour
{
    public static int patientIndex = 0;

    public static bool[3] userResponse;

    void Start()
    {
        ResetScore();
    }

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
        for (int i =0; i < userResponse.Length; i++)
        {
            userResponse[i] = false;
        }
    }

}
