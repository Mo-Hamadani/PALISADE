using UnityEngine;

public class TurretAim : MonoBehaviour
{
    public Transform turretHead;      // the part that rotates (can be this transform)
    public float turnSpeed = 0.8f;
    public bool yAxisOnly = true;     // keep the turret level

    int count = 0;
    int RotationDirection = 1;

    private FieldOfView fov;

    private void Awake()
    {
        fov = GetComponent<FieldOfView>();
        if (turretHead == null) turretHead = transform;
    }

    private void Update()
    {   
        Vector3 dir = fov.playerRef.transform.position - turretHead.position;
        if (yAxisOnly) dir.y = 0f;
        if (!fov.canSeePlayer || fov.playerRef == null);
            transform.Rotate(0, 30 * Time.deltaTime * RotationDirection , 0);
            count++;
            if (count > 100 / (30 * Time.deltaTime))
            {
                RotationDirection = -RotationDirection;
                count = 0;
            }
        
        if (fov.canSeePlayer && fov.playerRef != null)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            turretHead.rotation = Quaternion.Slerp(turretHead.rotation, targetRot, turnSpeed * Time.deltaTime);
        }
        //if (dir.sqrMagnitude < 0.001f) return;

    }
}