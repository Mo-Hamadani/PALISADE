//using System.Numerics;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public GameObject BULLET;
    public Transform TurretHead;
    public Transform Barrel;
    public LayerMask whatIsFlare;
    public float shootforce;
    public float firerate;
    private bool Shooting = true;
    private FieldOfView fov;
    private Transform PlayerTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        fov = GetComponent<FieldOfView>();
        PlayerTransform = FindAnyObjectByType<PlayerMovement>().transform; // removed public variable here so prefab works abit better -mo
    }

    // Update is called once per frame
    void Update()
    {
        Debug.DrawRay(TurretHead.position, (PlayerTransform.position - TurretHead.position).normalized * 10f, Color.red);
        if ((fov.canSeePlayer && fov.playerRef != null) || fov.canSeeFlare)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (!Shooting)
            return;
        Shooting = false;
        Vector3 forceDirection = PlayerOrFlare();
        Vector3 force = forceDirection * shootforce;
        Vector3 spawnPosition = transform.position + forceDirection + (Vector3.down* 1f );
        GameObject Projectile = Instantiate(BULLET, spawnPosition, Quaternion.LookRotation(forceDirection));
        Debug.Log("Fired");
        Rigidbody rb = Projectile.GetComponent<Rigidbody>();
        rb.AddForce(force, ForceMode.Impulse);
        Destroy(Projectile, 1f);
        Invoke(nameof(ResetShoot), firerate);
    }

    void ResetShoot()
    {
        Shooting = true;
    }


    public Vector3 PlayerOrFlare()
    {
        Vector3 forceDirection =
            (PlayerTransform.position - TurretHead.position).normalized;

        if (fov.canSeeFlare)
        {
            Collider[] flares = Physics.OverlapSphere(transform.position, fov.radius, whatIsFlare);

            if (flares.Length > 0)
            {
                Vector3 flarePos = GetClosest(flares).transform.position;
                forceDirection = (flarePos - TurretHead.position).normalized;
            }
        }

        return forceDirection;
    }


    Collider GetClosest(Collider[] cols)
    {
        //Finds closest rat from array of colliders
        Collider closest = cols[0];
        float best = float.MaxValue;
        foreach (Collider c in cols)
        {
            float d = (c.transform.position - transform.position).sqrMagnitude;
            if (d < best) { best = d; closest = c; }
        }
        return closest;
    }
}


