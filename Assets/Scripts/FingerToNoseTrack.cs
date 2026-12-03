using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FingerToNoseTrack : MonoBehaviour
{
    [SerializeField] private GameObject arm;
    [SerializeField] private GameObject forearm;
    [SerializeField] private GameObject indexFinger1;
    [SerializeField] private GameObject indexFinger2;
    [SerializeField] private GameObject indexFinger3;
    [SerializeField] private Animator patientAnimator;
    [SerializeField] private bool isAnimatorEnabled = true;


    private IEnumerator fingerToNoseCoroutine;
    [SerializeField] Vector3 armInitialTargetRotation;
    [SerializeField] Vector3 forearmInitialTargetRotation;
    [SerializeField] Vector3 armSecondaryTargetRotation;
    [SerializeField] Vector3 forearmSecondaryTargetRotation;
    [SerializeField] Vector3 indexFingerTargetRotation;
    public float slerpSpeed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButton(0) && !isAnimatorEnabled)
        {
            StartCoroutine(FingerToNoseManual());
        }
        /*else if(Input.GetMouseButtonUp(0) && !isAnimatorEnabled)
        {
            StopCoroutine(FingerToNoseManual());
        }*/
    }

    public void DisableAnimator()
    {
        isAnimatorEnabled = false;
        patientAnimator.enabled = false;
    }

    private IEnumerator FingerToNoseManual()
    {
        //ARM INITIAL ROTATION
        Vector3 armStartRotation = arm.transform.eulerAngles;
        //Vector3 armTargetRotation = new Vector3(0f, 0f, 135f);

        //CONVERTING EULER ANGLES TO QUATERNION AAAAAAAAAAARGH
        Quaternion armStartQuaternion = Quaternion.Euler(armStartRotation);
        Quaternion armTargetQuaternion = Quaternion.Euler(armInitialTargetRotation);

            
        float clampedDeltaTime = Mathf.Clamp01(Time.deltaTime * slerpSpeed);


        //Debug.Log("Click! Testing movement of right arm");
        arm.transform.rotation = Quaternion.Slerp(armStartQuaternion, armTargetQuaternion, clampedDeltaTime);
        //Debug.Log(arm.transform.rotation);


        //FOREARM INITIAL ROTATION
        Vector3 forearmStartRotation = forearm.transform.eulerAngles;
        //Vector3 forearmTargetRotation = new Vector3(45f, 0f, 0f);

        Quaternion forearmStartQuaternion = Quaternion.Euler(forearmStartRotation);
        Quaternion forearmTargetQuaternion = Quaternion.Euler(forearmInitialTargetRotation);

        forearm.transform.rotation = Quaternion.Slerp(forearmStartQuaternion, forearmTargetQuaternion, clampedDeltaTime);

        //INDEX FINGER INITIAL ROTATION
        Vector3 indexFinger1StartRotation = indexFinger1.transform.eulerAngles;
        
        Quaternion indexFinger1StartQuaternion = Quaternion.Euler(indexFinger1StartRotation);
        Quaternion indexFinger1TargetQuaternion = Quaternion.Euler(indexFingerTargetRotation);

        indexFinger1.transform.rotation = Quaternion.Slerp(indexFinger1StartQuaternion, indexFinger1TargetQuaternion, clampedDeltaTime);

        //INDEX FINGER 2 INITIAL ROTATION
        Vector3 indexFinger2StartRotation = indexFinger2.transform.eulerAngles;

        Quaternion indexFinger2StartQuaternion = Quaternion.Euler(indexFinger2StartRotation);
        Quaternion indexFinger2TargetQuaternion = Quaternion.Euler(indexFingerTargetRotation);

        indexFinger2.transform.rotation = Quaternion.Slerp(indexFinger2StartQuaternion, indexFinger2TargetQuaternion, clampedDeltaTime);

        //INDEX FINGER 3 INITIAL ROTATION
        Vector3 indexFinger3StartRotation = indexFinger3.transform.eulerAngles;

        Quaternion indexFinger3StartQuaternion = Quaternion.Euler(indexFinger3StartRotation);
        Quaternion indexFinger3TargetQuaternion = Quaternion.Euler(indexFingerTargetRotation);

        indexFinger3.transform.rotation = Quaternion.Slerp(indexFinger3StartQuaternion, indexFinger3TargetQuaternion, clampedDeltaTime);

        if(armStartQuaternion == armTargetQuaternion && forearmStartQuaternion == forearmTargetQuaternion && indexFinger1StartQuaternion == indexFinger1TargetQuaternion && indexFinger2StartQuaternion == indexFinger2TargetQuaternion && indexFinger3StartQuaternion == indexFinger3TargetQuaternion)
        {
            Debug.Log("Arm, forearm, and index finger have reached their target rotations.");
            yield return new WaitForSeconds(0.5f);
        }
        
        //ARM SECONDARY ROTATION
        Vector3 armSecondaryStartRotation = arm.transform.eulerAngles;

        Quaternion armSecondaryStartQuaternion = Quaternion.Euler(armSecondaryStartRotation);
        Quaternion armSecondaryTargetQuaternion = Quaternion.Euler(armSecondaryTargetRotation);

        arm.transform.rotation = Quaternion.Slerp(armSecondaryStartQuaternion, armSecondaryTargetQuaternion, clampedDeltaTime);

        arm.transform.eulerAngles = armStartRotation;
        forearm.transform.eulerAngles = forearmStartRotation;

        StopCoroutine(FingerToNoseManual());
        isAnimatorEnabled = true;

    }
}
