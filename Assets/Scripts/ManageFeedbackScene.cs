using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class ManageFeedbackScene : MonoBehaviour
{
    private ManageMainUIButtons manageMainUIButtons;
    private static bool[] answerKey = new bool[3] {true, true, true}; //true = stroke
    [SerializeField] private GameObject[] patientFeedbackPanel;
    [SerializeField] private GameObject[] patientFeedbackIcon;
    public Sprite[] answerIcon = new Sprite[2]; //0 = correct, 1 = incorrect

    [SerializeField] private GameObject panelRestartExit;


    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        manageMainUIButtons = GetComponent<ManageMainUIButtons>();
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        foreach (GameObject panel in patientFeedbackPanel)
        {
            panel.SetActive(false);
        }
        foreach (GameObject icon in patientFeedbackIcon)
        {
            icon.SetActive(false);
        }
    }
    
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex != 5)
        {
            return;
        }
        GameObject curtainSetup = GameObject.FindGameObjectWithTag("EmergencyDepartment");
        Animator curtainAnimator = curtainSetup.GetComponent<Animator>();
        
        CurtainManager.CloseCurtains();
        
        foreach (GameObject panel in patientFeedbackPanel)
        {
            panel.SetActive(false);
        }
        foreach (GameObject icon in patientFeedbackIcon)
        {
            icon.SetActive(false);
        }

        StartCoroutine(GiveFeedback(2f));
       
    }
    
    private IEnumerator GiveFeedback(float delay)
    {
        yield return new WaitForSeconds(2f);
        for (int i = 0; i < patientFeedbackPanel.Length; i++)
        {
            patientFeedbackPanel[i].SetActive(true);
            yield return new WaitForSeconds(1f);
            if (ScoreTracker.userResponse[i] == answerKey[i])
            {
                patientFeedbackIcon[i].SetActive(true);
                patientFeedbackIcon[i].GetComponent<Image>().sprite = answerIcon[0];
            }
            else
            {
                patientFeedbackIcon[i].SetActive(true);
                patientFeedbackIcon[i].GetComponent<Image>().sprite = answerIcon[1];
            }
            yield return new WaitForSeconds(delay);
        }
        panelRestartExit.SetActive(true);
    }

}