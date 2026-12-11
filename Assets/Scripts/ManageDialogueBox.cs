using System.Reflection;
using UnityEngine;

public class ManageDialogueBox: MonoBehaviour

//most all is connected in ManagePatientRoomScene, this is very small supplements.
{
    [SerializeField] private GameObject patient;
    public static int chartMinimized = 0;
    
    public void ConnectEnterRoom(string animation)
    {
        GameObject mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        mainCamera.GetComponent<ManagePatientRoomScene>().EnterRoom();

        //GameObject mainUIPanel = GameObject.FindGameObjectWithTag("MainUI");
        //mainUIPanel.SetActive(true);

        patient.GetComponent<Animator>().SetTrigger(animation);
    }

    public void ChartMinimized()
    {
        chartMinimized = 1;
    }
    
}
