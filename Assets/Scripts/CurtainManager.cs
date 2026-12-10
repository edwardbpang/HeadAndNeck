using UnityEngine;
using System.Collections;

public class CurtainManager : MonoBehaviour
{
    public static GameObject curtainSetup;
    public static Animator curtainAnimator;

    void Start()
    {
        FindCurtains();
        Debug.Log(curtainSetup.name);
    }

    // Update is called once per frame
    public static void FindCurtains()
    {
        if (curtainSetup == null || curtainAnimator == null)
        {
            curtainSetup = GameObject.FindGameObjectWithTag("EmergencyDepartment");
            curtainAnimator = curtainSetup.GetComponent<Animator>();
        }
    }

    /*public void StartGame()//when Start button pressed
    {
        gameStarted = false;
        ScoreTracker.patientIndex = 1;
        StartCoroutine(StartSequence());
    }

    public IEnumerator StartSequence()
    {
        yield return new WaitUntil(() => gameStarted == true);
        SceneManager.LoadScene(2);
    }*/
}
