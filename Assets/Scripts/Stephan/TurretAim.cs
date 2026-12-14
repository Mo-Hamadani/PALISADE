using UnityEngine;

public class TurretAim : MonoBehaviour
{
    public Transform turretHead;      // the part that rotates (can be this transform)
    public float turnSpeed = 0.8f;
    public bool yAxisOnly = true;     // keep the turret level

    int count = 0;
    int RotationDirection = 1;


    private FieldOfView fov;
    private LightControl Light;

    [SerializeField] private float scanAngle = 45f;
    [SerializeField] private float scanSpeed = 1f;
    private Quaternion InitialLocalRotation;
    private bool wasAiming;
    private float scanStartTime;


    private void Awake()
    {
        if (turretHead == null) turretHead = transform;
        fov = GetComponent<FieldOfView>();
        Light = GetComponent<LightControl>();
        InitialLocalRotation = turretHead.localRotation;
        scanStartTime = Time.time;
    }

    private void Update()
    {   
        bool canAim = fov.canSeePlayer && fov.playerRef != null;

        if (canAim)
        {
            Vector3 directionToPlayer = fov.playerRef.transform.position - turretHead.position;
            if (yAxisOnly) directionToPlayer.y = 0f;

            if (directionToPlayer.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);
                turretHead.rotation = Quaternion.Slerp(turretHead.rotation, targetRotation, turnSpeed * Time.deltaTime);
            }
        

            wasAiming = true;
            Light.On();
            return;
        }

        Light.Off();

        if (wasAiming)
        {
            turretHead.localRotation = Quaternion.Slerp(turretHead.localRotation, InitialLocalRotation, turnSpeed * Time.deltaTime);
            if (Quaternion.Angle(turretHead.localRotation, InitialLocalRotation) < 0.1f)
            {
                wasAiming = false;
                scanStartTime = Time.time;
            }
            return;
        }
        float angle = Mathf.Sin((Time.time - scanStartTime) * scanSpeed) * scanAngle;
        turretHead.localRotation = InitialLocalRotation * Quaternion.Euler(0f, angle, 0f);

    }

}



//     private void Update()
//     {   
//         Vector3 dir = fov.playerRef.transform.position - turretHead.position;
//         if (yAxisOnly) dir.y = 0f;
//         if (!fov.canSeePlayer || fov.playerRef == null);
//             transform.Rotate(0, 30 * Time.deltaTime * RotationDirection , 0);
//             count++;
//             if (count > 100 / (30 * Time.deltaTime))
//             {
//                 RotationDirection = -RotationDirection;
//                 count = 0;
//             }
        
//         if (fov.canSeePlayer && fov.playerRef != null)
//         {
//             Debug.Log("Can see player");
//             Quaternion targetRot = Quaternion.LookRotation(dir);
//             turretHead.rotation = Quaternion.Slerp(turretHead.rotation, targetRot, turnSpeed * Time.deltaTime);
//             Light.On();
//         }
//         else
//         {
//             Light.Off();
//         }
//         //if (dir.sqrMagnitude < 0.001f) return;

//     }
// }