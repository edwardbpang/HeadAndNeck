using UnityEngine;

public class ScoreTracker : MonoBehaviour
{
    public static int patientIndex = 0;

    public static bool[] userResponse = new bool[3];

    void Start()
    {
        ResetScore();
        patientIndex = (int)Mathf.Clamp(patientIndex, 0, 3);
    }

    public static void StrokeCalled()
    {
        userResponse[patientIndex - 1] = true;
    }

    public static void StrokeNotCalled()
    {
        userResponse[patientIndex - 1] = false;
    }

    public static void ResetScore()
    {
        patientIndex = 0;
        for (int i = 0; i < userResponse.Length - 1; i++)
        {
            userResponse[i] = false;
        }
    }

}
