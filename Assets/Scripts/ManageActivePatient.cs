using UnityEngine;
using UnityEngine.SceneManagement;

public class ManageActivePatient : MonoBehaviour
{
    public static int patientIndex = 1;
    [SerializeField] private GameObject curtainSetup;
    ManageFrontCurtain manageFrontCurtain;
    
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
            manageFrontCurtain.CurtainTransition();
            patientIndex ++;
        }
    }

    
}
