using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance = null;
    public int nextSceneIndex = 1; //increases scene index to go to the next scene
    private int sceneCount;
    private ScoreTracker scoreTracker;
    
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
        //SceneManager.LoadScene(1); //loading scene 1 by index
    }

    public void OnStartGame()
    {
        ManageActivePatient.patientIndex = 1;
        SceneManager.LoadScene(2, LoadSceneMode.Single);
        //StartCoroutine(StartSequence());
    }

    public IEnumerator StartSequence()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(2);
    }

    public void StrokeAlert()
    {
        SceneManager.LoadScene(3, LoadSceneMode.Single); //scene 3 stroke
        scoreTracker.StrokeCalled();
    }

    public void GoHome() 
    {
        SceneManager.LoadScene(4, LoadSceneMode.Single); //scene 4 go home
        scoreTracker.StrokeNotCalled();
    }


    public void RestartGame()
    {
        SceneManager.LoadScene(1, LoadSceneMode.Single); //scene 1 starting scene
        scoreTracker.ResetScore();
    }

    public void OnExitGame()
    {
        Application.Quit();
    }

    public void OnNextClick()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;

        if (currentScene < SceneManager.sceneCountInBuildSettings - 1)
        {
            SceneManager.LoadScene(currentScene + 1, LoadSceneMode.Single);
        }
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
