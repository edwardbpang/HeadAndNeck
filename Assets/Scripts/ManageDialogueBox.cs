using UnityEngine;

public class ManageDialogueBox: MonoBehaviour

//most all is connected in ManagePatientRoomScene, this is very small supplements.
{
    public void ConnectEnterRoom()
    {
        GameObject mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        mainCamera.GetComponent<ManagePatientRoomScene>().EnterRoom();
    }


    
}
