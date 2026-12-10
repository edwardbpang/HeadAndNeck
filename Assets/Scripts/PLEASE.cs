using UnityEngine;

public class PLEASE : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Stroked()
    {
        GameObject gameManager = GameObject.FindGameObjectWithTag("GameManager");
        gameManager.GetComponent<GameManager>().StrokeAlert();
    }

    public void GoHome()
    {
        GameObject gameManager = GameObject.FindGameObjectWithTag("GameManager");
        gameManager.GetComponent<GameManager>().GoHome();
    }

    public void OnExitGame()
    {
        Application.Quit();
    }

    public void OnNextPatient()
    {
        GameObject gameManager = GameObject.FindGameObjectWithTag("GameManager");
        gameManager.GetComponent<ManageActivePatient>().OnNextPatient();
    }

    public void RestartGame()
    {
        GameObject gameManager = GameObject.FindGameObjectWithTag("GameManager");
        gameManager.GetComponent<GameManager>().RestartGame();
    }

}
