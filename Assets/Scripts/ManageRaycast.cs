using System.Reflection;
using UnityEngine;

public class ManageRaycast : MonoBehaviour
{
    [SerializeField] private GameObject gaitTriggerObj;
    [SerializeField] private GameObject fNTriggerObj;
    [SerializeField] private GameObject chknTriggerObj;

    [SerializeField] private GameObject patient;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Debug.DrawRay(ray.origin, ray.direction * 1000.0f, Color.blue);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1000f))
        {
            Debug.Log ("RayCast on " + hit.collider.gameObject.transform.name);
            if (hit.collider.gameObject.transform.GetComponent<Outline>() != null)
            {
                hit.collider.gameObject.transform.GetComponent<Outline>().enabled = !hit.collider.gameObject.transform.GetComponent<Outline>().enabled;
            }

            if (Input.GetMouseButtonDown(0) && hit.collider.gameObject.transform.name == "Pants")
            {
                Debug.Log ("Clicked on " + hit.collider.gameObject.transform.name);
                patient.GetComponent<Animator>().enabled = true;
                patient.GetComponent<Animator>().Play("PatientThreeWalkAnim");
                Invoke("StopAnimation", 730f);
   
            }

            /*if (Input.GetMouseButtonUp(0))
            {
                Debug.Log ("Clicked on " + hit.collider.gameObject.transform.name);

            }*/
        }
        /*else
        {
            if (obj != null)
            {
                obj = null;
            }
        }*/
    }

    public void StopAnimation()
    {
        patient.GetComponent<Animator>().enabled = false;
    }

    /*void OnMouseOver()
    {
        Debug.Log("Mouse is over GameObject.");

        gaitTriggerObj.GetComponent<Outline>().enabled = true;
        if (gaitTriggerObj.GetComponent<Outline>().enabled == true)
        {
            fNTriggerObj.GetComponent<Outline>().enabled = false;
            chknTriggerObj.GetComponent<Outline>().enabled = false;
        }

        fNTriggerObj.GetComponent<Outline>().enabled = true;
        if (fNTriggerObj.GetComponent<Outline>().enabled == true)
        {
            gaitTriggerObj.GetComponent<Outline>().enabled = false;
            chknTriggerObj.GetComponent<Outline>().enabled = false;
        }

        chknTriggerObj.GetComponent<Outline>().enabled = true;
        if (chknTriggerObj.GetComponent<Outline>().enabled == true)
        {
            gaitTriggerObj.GetComponent<Outline>().enabled = false;
            fNTriggerObj.GetComponent<Outline>().enabled = false;
        }
    }

    void OnMouseExit()
    {
        Debug.Log("Mouse is no longer on GameObject.");
        gaitTriggerObj.GetComponent<Outline>().enabled = false;
        fNTriggerObj.GetComponent<Outline>().enabled = false;
        chknTriggerObj.GetComponent<Outline>().enabled = false;

    }*/
}
