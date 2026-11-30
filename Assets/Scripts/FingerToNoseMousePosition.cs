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
        Vector3 targetPosition = Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y - 1f, distanceFromCamera));
        handRigidbody.position = Vector3.Lerp(handRigidbody.position, targetPosition, Time.deltaTime * 10f);
        Debug.Log(handRigidbody.position);
    }
}
