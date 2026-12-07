using UnityEngine;

public class ScoreTracker : MonoBehaviour
{
    public int patientCount = 3;
    public static bool pt1Score = false;
    public static bool pt2Score = false;
    public static bool pt3Score = false;
    //public List<GameObjects> patients = new List<Patient>();
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void CorrectAnswer()
    {
        if (ManageActivePatient.patientIndex == 1)
        {
            pt1Score = true;
        }
        if (ManageActivePatient.patientIndex == 2)
        {
            pt2Score = true;
        }
        if (ManageActivePatient.patientIndex == 3)
        {
            pt3Score = true;
        }
    }
    public void ResetScore()
    {
        ManageActivePatient.patientIndex = 0;
        pt1Score = false;
        pt2Score = false;
        pt3Score = false;
    }

}
