using UnityEngine;

public class ManageExamUI : MonoBehaviour
{ //probs will scrap this code
    [SerializeField] GameObject stethoscope;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseEnter()
    {
        stethoscope.GetComponent<Outline>().enabled = true;
    }
    void OnMouseExit()
    {
        stethoscope.GetComponent<Outline>().enabled = false;
    }
}
