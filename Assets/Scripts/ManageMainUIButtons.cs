using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine.UI;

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

    public void RestartGame()
    {
        SceneManager.LoadScene(1); //scene 1 starting scene
        ScoreTracker.ResetScore();
    }

    public void OnClickNext()//same method for both Next Patient and Go to Feedback Bt
    {
        if (ScoreTracker.patientIndex == 3)
        {
            SceneManager.LoadScene(5, LoadSceneMode.Single);//feedback
            ScoreTracker.patientIndex = 0;
        }
        else
        {
            SceneManager.LoadScene(2, LoadSceneMode.Single);//next patient
            ScoreTracker.patientIndex ++;
        }
    }
    public void ShowIndexedBt(GameObject[] btArray)
    {
        if (ScoreTracker.patientIndex == 3)
        {
            btArray[0].SetActive(false); // disable nextpt bt
            
            btArray[1].SetActive(true); //show feedback bt
            btArray[1].GetComponent<Animator>().Play("FadeBtAnim", -1, 0f);
        }
        else
        {
            btArray[1].SetActive(false); // disable feedback bt

            btArray[0].SetActive(true); // show nextpt bt
            btArray[0].GetComponent<Animator>().Play("FadeBtAnim", -1, 0f);
        }

    }
}
