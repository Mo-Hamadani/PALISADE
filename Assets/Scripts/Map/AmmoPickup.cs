using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    SphereCollider triggerBox;
    PlayerMovement playerMovementScript;
    Shooting shootingScript;
    CapsuleCollider playerCollider;

    void Start()
    {
        playerMovementScript = FindAnyObjectByType<PlayerMovement>();
        playerCollider = playerMovementScript.GetComponent<CapsuleCollider>();
        shootingScript = FindAnyObjectByType<Shooting>();

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == playerCollider && shootingScript.ammo < 6)
        {
            shootingScript.ammo++;
            shootingScript.UpdateAmmoUI();
            Destroy(gameObject);
        }
    }

}