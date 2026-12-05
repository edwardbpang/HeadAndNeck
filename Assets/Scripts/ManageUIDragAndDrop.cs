using UnityEngine;

public class ManageUIDragAndDrop : MonoBehaviour
{
    private Vector3 delta;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnStartClicking()
    {
        delta = Input.mousePosition - transform.position;
        transform.position = Input.mousePosition - delta;
        transform.SetAsLastSibling();
    }

    public void OnDragObj()
    {
        transform.position = Input.mousePosition - delta;
        transform.SetAsLastSibling();

    }
}
