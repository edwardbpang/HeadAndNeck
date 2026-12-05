using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FingerToNoseTrack : MonoBehaviour
{
    [Header("Body Parts")]
    [SerializeField] private GameObject arm;
    [SerializeField] private GameObject forearm;
    [SerializeField] private GameObject hand;
    /*[SerializeField] private GameObject indexFinger1;
    [SerializeField] private GameObject indexFinger2;
    [SerializeField] private GameObject indexFinger3;*/
    [SerializeField] private Animator patientAnimator;
    [SerializeField] private bool isAnimatorEnabled = true;


    private IEnumerator fingerToNoseCoroutine;

    [Header("Target Rotations")]
    [SerializeField] Vector3 armInitialTarget;
    [SerializeField] Vector3 forearmInitialTarget;
    [SerializeField] Vector3 armSecondaryTarget;
    [SerializeField] Vector3 forearmSecondaryTarget;
    [SerializeField] Vector3 indexFingerTarget;

    [Header("Modifier Numbers")]
    // TESTING QUATERNION CLAMP
    public float minXRotation = 0f;
    public float maxXRotation = 90f;
    public float minYRotation = -10f;
    public float maxYRotation = 130f;
    public float minZRotation = 30f;
    public float maxZRotation = 60f;
    
    private float targetXRotation;
    private float targetYRotation;
    private float targetZRotation;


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
    }

    public void DisableAnimator()
    {
        isAnimatorEnabled = false;
        patientAnimator.enabled = false;
    }

    private IEnumerator FingerToNoseManual()
    {
        //ARM INITIAL ROTATION IN EULER ANGLES
        Vector3 armStartRotation = arm.transform.eulerAngles;
        Vector3 armFinalRotation = armStartRotation + armInitialTarget;

        Vector3 armFinalRotationEuler = new Vector3(targetXRotation, targetYRotation, targetZRotation);

        targetZRotation = Mathf.Clamp(targetZRotation, minZRotation, maxZRotation);
        targetYRotation = Mathf.Clamp(targetYRotation, minYRotation, maxYRotation);
        targetXRotation = Mathf.Clamp(targetXRotation, minXRotation, maxXRotation);

        //CONVERTING EULER ANGLES TO QUATERNION AAAAAAAAAAARGH
        Quaternion armStartQuaternion = Quaternion.Euler(armStartRotation);
        Quaternion armTargetQuaternion = Quaternion.Euler(armFinalRotationEuler);

        float clampedDeltaTime = Mathf.Clamp01(Time.deltaTime * slerpSpeed);

        arm.transform.rotation = Quaternion.Slerp(armStartQuaternion, armTargetQuaternion, clampedDeltaTime);


        /*//FOREARM INITIAL ROTATION
        Vector3 forearmStartRotation = forearm.transform.eulerAngles;

        Quaternion forearmStartQuaternion = Quaternion.Euler(forearmStartRotation);
        Quaternion forearmTargetQuaternion = Quaternion.Euler(forearmInitialTarget);
        Quaternion forearmOffsetQuaternion = forearmStartQuaternion * forearmTargetQuaternion;

        forearm.transform.rotation = Quaternion.Slerp(forearmStartQuaternion, forearmOffsetQuaternion, clampedDeltaTime);

        yield return new WaitForSeconds(2f);
        
        //TESTING MOUSE POSITION TRACKING
        Vector3 mousePosition = Input.mousePosition;
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, 1f));
        hand.transform.position = Vector3.Lerp(hand.transform.position, mouseWorldPosition, Time.deltaTime * 10f);
        */

        yield return null;

        StopCoroutine(FingerToNoseManual());

    }
}
