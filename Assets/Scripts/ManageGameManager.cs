using UnityEngine;
using UnityEngine.SceneManagement;

public class ManageGameManager : MonoBehaviour
{
    public static ManageGameManager instance = null;
    public int nextSceneIndex = 1; //increases scene index to go to the next scene
    private int sceneCount;
    public static int patientIndex = 0;
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            Init();
        }

        DontDestroyOnLoad(this);
        sceneCount = SceneManager.sceneCountInBuildSettings;
    }

    void Init()
    {
        SceneManager.LoadScene(1); //loading scene 1 by index
    }

    public void OnStartGame()
    {
        SceneManager.LoadScene(2);
        patientIndex = 1;
    }

    public void OnNextPatient()
    {
        if (patientIndex == 3) //patient count
        {
            SceneManager.LoadScene(7);//feedback
            patientIndex = 0;
        }
        else
        {
            SceneManager.LoadScene(2);//scene 1 patient
            patientIndex ++;
        }
    }


    public void StrokeAlert()
    {
        SceneManager.LoadScene(6); //scene 6 stroke
    }

    public void GoHome() 
    {
        SceneManager.LoadScene(5); //scene 5 go home
    }


    public void RestartGame()
    {
        SceneManager.LoadScene(1); //scene 1 starting scene
        patientIndex = 0;
    }



}

/*
public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadSceneByIndex(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void OnNextClick()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;

        if (currentScene < SceneManager.sceneCountInBuildSettings - 1)
        {
            SceneManager.LoadScene(currentScene + 1);
        }
    }

    public void OnPreviousClick() 
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;

        if (currentScene > 0)
        {
            SceneManager.LoadScene(currentScene - 1);
        }
    }*/
