using UnityEngine;

public class FingerToNoseMousePosition : MonoBehaviour
{
    public Rigidbody handRigidbody;
    public float distanceFromCamera = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousePosition = Input.mousePosition;
        Vector3 targetPosition = new Vector3(0f, -0.3f, 0f);
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, distanceFromCamera));
        Vector3 offset = mouseWorldPosition + targetPosition;
        
        handRigidbody.position = Vector3.Lerp(handRigidbody.position, offset, Time.deltaTime * 10f);
        //Debug.Log(handRigidbody.position);
    }
}
