using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;

public class ManageMainUIButtons : MonoBehaviour
{
    private bool gameStarted = false;

    public void StartGame()//when Start button pressed
    {
        gameStarted = false;
        ScoreTracker.patientIndex = 1;
        StartCoroutine(StartSequence());
    }

    public IEnumerator StartSequence()
    {
        yield return new WaitUntil(() => gameStarted == true);
        SceneManager.LoadScene(2);
    }

    public void TitleSequence()
    {
        gameStarted = true;
    }
    
    public void StrokeAlert()
    {
        SceneManager.LoadScene(3); //scene 3 stroke
        ScoreTracker.StrokeCalled();
    }

    public void GoHome() 
    {
        SceneManager.LoadScene(4); //scene 4 go home
        ScoreTracker.StrokeNotCalled();
    }

    public void OnExitGame()
    {
        Application.Quit();
    }

    public void OnNextPatient()//Can also be used for Go to Feedback Bt
    {
        if (ScoreTracker.patientIndex == 3) //patient count
        {
            SceneManager.LoadScene(5, LoadSceneMode.Single);//feedback
            ScoreTracker.patientIndex = 0;
        }
        else
        {
            SceneManager.LoadScene(2, LoadSceneMode.Single);
            ScoreTracker.patientIndex ++;
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(1); //scene 1 starting scene
        ScoreTracker.ResetScore();
    }

}
