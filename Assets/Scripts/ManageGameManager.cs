using UnityEngine;
using UnityEngine.SceneManagement;

public class ManageGameManager : MonoBehaviour
{
    public static ManageGameManager instance = null;
    public int nextSceneIndex = 1; //increases scene index to go to the next scene
    private int sceneCount;
    public int patientIndex = 0;
    public int patientCount = 3;
    public static bool pt1Score = false;
    public static bool pt2Score = false;
    public static bool pt3Score = false;
    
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
        if (patientIndex == patientCount)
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

        if (patientIndex == 1)
        {
            pt1Score = true;
        }
        if (patientIndex == 2)
        {
            pt2Score = true;
        }
        if (patientIndex == 3)
        {
            pt3Score = true;
        }
    }

    public void GoHome() 
    {
        SceneManager.LoadScene(5); //scene 5 go home

        if (patientIndex == 1)
        {
            pt1Score = false;
        }
        if (patientIndex == 2)
        {
            pt2Score = false;
        }
        if (patientIndex == 3)
        {
            pt3Score = false;
        }
    }


    public void RestartGame()
    {
        SceneManager.LoadScene(1); //scene 1 starting scene
        patientIndex = 0;
        pt1Score = false;
        pt2Score = false;
        pt3Score = false;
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
