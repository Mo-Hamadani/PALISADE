using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;


public class Shooting : MonoBehaviour
{
    public float strength = 1;
    public GameObject FlareProjectile;
    public GameObject rightHand;
    public Inventory Inventory;
    Animator rightHandAnim;
    Camera cam;
    bool inventoryOpen = false;

    public int ammo = 6;


    void Start()
    {
        cam = GetComponentInChildren<Camera>();
        rightHandAnim = rightHand.GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        inventoryOpen = Inventory.open;

        if (Mouse.current.leftButton.wasPressedThisFrame && !inventoryOpen) // shooting
        {
            Vector3 spawnLocation = (0.04f * Vector3.down) + (0.5f * cam.transform.forward) + cam.transform.position;
            
            GameObject flare = Instantiate(FlareProjectile, spawnLocation, cam.transform.rotation);
            Rigidbody flareRb = flare.GetComponent <Rigidbody>();
            flareRb.linearVelocity = (cam.transform.forward+(Vector3.up * 0.1f)) * strength;

            StartCoroutine(UpdateRightHand());
        }
    }
    IEnumerator UpdateRightHand()
    {
        rightHandAnim.SetBool("Shooting?", true);
        yield return new WaitForSeconds(.2f);
        rightHandAnim.SetBool("Shooting?", false);

    }

}
