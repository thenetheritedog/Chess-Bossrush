using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.DualShock;

public class CameraManager : MonoBehaviour
{
    [SerializeField] float sens;

    [SerializeField] LayerMask defaultMask;
    [SerializeField] LayerMask entity;

    [SerializeField] AnimationCurve moveTo;
    Vector3 oldLookingDir;
    float elapsedTime;

    public bool lockingOn;

    FighterPlayerManager player;

    float rotateY;
    float rotateX;

    GameObject rotateObj;

    Vector3 cameraBasePos;

    

    Enemy lockOnTarget;

    private void Start()
    {
        rotateObj=transform.GetChild(0).gameObject;
        cameraBasePos = rotateObj.transform.localPosition;
        player = FindAnyObjectByType<FighterPlayerManager>();
    }

    private void Update()
    {

        Vector3 lookDir = transform.rotation * cameraBasePos;
        if (Physics.SphereCast(transform.position, 0.5f, lookDir.normalized, out RaycastHit hit, cameraBasePos.magnitude, defaultMask))
        {
            Vector3 changeCameraPos = rotateObj.transform.localPosition;
            changeCameraPos = Vector3.ClampMagnitude(cameraBasePos, hit.distance - 0.4f);
            changeCameraPos = Vector3.Lerp(changeCameraPos, changeCameraPos.normalized * (hit.distance - 0.4f), 15f * Time.deltaTime);
            rotateObj.transform.localPosition = changeCameraPos;
        }
        else
            rotateObj.transform.localPosition = cameraBasePos;

        transform.position = Vector3.Lerp(transform.position, player.transform.position + Vector3.up * 1.5f, 15f * Time.deltaTime);
        if (lockingOn && lockOnTarget != null)
        {
            transform.forward = lockOnTarget.transform.position - transform.position + 1.5f * Vector3.up;
            if (elapsedTime < 0.15f)
            {
                transform.forward = Vector3.LerpUnclamped(oldLookingDir,transform.forward,moveTo.Evaluate(elapsedTime));
                elapsedTime += Time.deltaTime;
            }
        }
        Camera.main.transform.forward = rotateObj.transform.forward;
        if (Time.timeScale != 1f)
        {
            Camera.main.transform.forward += rotateObj.transform.right * Mathf.Sin(100 * Time.time)/50;
            Camera.main.transform.forward += rotateObj.transform.up * Mathf.Cos(100 * Time.time + 3f)/50;
        }

    }
    public void MoveCamera(Vector2 moved)
    {
        if (lockingOn)
            return;
        rotateY += moved.x * sens;
        rotateX -= moved.y * sens;
        rotateX = Mathf.Clamp(rotateX, -45f,45f);
        transform.rotation = Quaternion.Euler(rotateX,rotateY,0);
    }

    void CheckLockOn()
    {
        Collider[] hitObjects = Physics.OverlapSphere(transform.position, 30f, entity);
        GameObject lockingOn = null;
        float distance = Mathf.Infinity;
        foreach (Collider collider in hitObjects) 
        {
            Vector3 distanceVec = collider.transform.position - transform.position;
            if (Vector3.Angle(distanceVec.normalized, transform.forward) > 45f)
                continue;
            if (distanceVec.magnitude > distance)
                continue;
            if (collider.GetComponent<Enemy>() == null) 
                continue;
            distance = distanceVec.magnitude;
            lockingOn = collider.gameObject;
        }
        if (lockingOn != null)
            lockOnTarget = lockingOn.GetComponent<Enemy>();
        else
            lockOnTarget=null;
    }

    public void SetUpLockOn()
    {
        CheckLockOn();
        if (lockOnTarget == null || lockingOn)
            lockingOn = false;
        else
        {
            lockingOn = true;
            elapsedTime = 0f;
            oldLookingDir = transform.forward;
        }
        rotateX = transform.eulerAngles.x;
        rotateY = transform.eulerAngles.y;
        if (rotateX > 160)
            rotateX -= 360;
    }

}
