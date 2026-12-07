using UnityEngine;
using UnityEngine.SceneManagement;

public class ManageStrokeScene : MonoBehaviour
{
    public Material[] ptAppearance = new Material[3];
    private Material ptMaterial;
    [SerializeField] private GameObject gameManager;
    private ManageGameManager manageGameManager;

    void Start()
    {
        ptMaterial = GetComponent<MeshRenderer>().material;
        manageGameManager = gameManager.GetComponent<ManageGameManager>();
    }

    void OnEnable()
    {
        Debug.Log("OnEnable called");
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("OnSceneLoaded: " + scene.name);
        Debug.Log(mode);
        ptMaterial = ptAppearance[ManageGameManager.patientIndex];
    }
}
