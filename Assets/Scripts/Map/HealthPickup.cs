using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    SphereCollider triggerBox;
    PlayerMovement playerMovementScript;
    Inventory inventoryScript;
    CapsuleCollider playerCollider;

    void Start()
    {
        playerMovementScript = FindAnyObjectByType<PlayerMovement>();
        playerCollider = playerMovementScript.GetComponent<CapsuleCollider>();
        inventoryScript = FindAnyObjectByType<Inventory>();

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == playerCollider && !inventoryScript.hasSyringe)
        {
            inventoryScript.SyringePickup();
            Destroy(gameObject);
        }
    }

}