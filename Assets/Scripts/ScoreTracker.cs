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
        if (ManageGameManager.patientIndex == 1)
        {
            pt1Score = true;
        }
        if (ManageGameManager.patientIndex == 2)
        {
            pt2Score = true;
        }
        if (ManageGameManager.patientIndex == 3)
        {
            pt3Score = true;
        }
    }
    public void ResetScore()
    {
        pt1Score = false;
        pt2Score = false;
        pt3Score = false;
    }

}
