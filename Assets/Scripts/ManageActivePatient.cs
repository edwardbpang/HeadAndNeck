using UnityEngine;
using UnityEngine.SceneManagement;

public class ManageActivePatient : MonoBehaviour
{
    public static int patientIndex = 3;
    ManagePatientScene managePatientScene;
    
    public void OnNextPatient()
    {
        if (patientIndex == 3) //patient count
        {
            SceneManager.LoadScene(5, LoadSceneMode.Single);//feedback
            patientIndex = 0;
        }
        else
        {
            SceneManager.LoadScene(2, LoadSceneMode.Single);
            //managePatientScene.CurtainTransition();
            patientIndex ++;
        }
    }

    
}
