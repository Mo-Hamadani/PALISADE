using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class Shooting : MonoBehaviour
{
    public float strength = 1;
    public GameObject FlareProjectile;
    public GameObject rightHand;
    public Inventory Inventory;
    public GameObject Bullet1;
    public GameObject Bullet2;
    public GameObject Bullet3;
    public GameObject Bullet4;
    public GameObject Bullet5;
    public GameObject Bullet6;

    Animator rightHandAnim;
    Camera cam;
    bool inventoryOpen = false;
    Image[] bulletImages;

    public int ammo = 6;


    void Start()
    {
        cam = GetComponentInChildren<Camera>();
        rightHandAnim = rightHand.GetComponent<Animator>();

        bulletImages = new Image[]
        {
            Bullet1.GetComponent<Image>(),
            Bullet2.GetComponent<Image>(),
            Bullet3.GetComponent<Image>(),
            Bullet4.GetComponent<Image>(),
            Bullet5.GetComponent<Image>(),
            Bullet6.GetComponent<Image>()
        };
        UpdateAmmoUI();
    }
    

    // Update is called once per frame
    void Update()
    {
        inventoryOpen = Inventory.open;

        if (Mouse.current.leftButton.wasPressedThisFrame && !inventoryOpen && ammo >0f) // shooting
        {
            ammo--;
            UpdateAmmoUI();

            Vector3 spawnLocation = (0.04f * Vector3.down) + (0.5f * cam.transform.forward) + cam.transform.position;
            
            GameObject flare = Instantiate(FlareProjectile, spawnLocation, cam.transform.rotation);
            //Sets clone flares to flare layer
            int flareLayer = LayerMask.NameToLayer("Flare");
            if (flareLayer >= 0)
            {
                flare.layer = flareLayer;
            }
            //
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

    public void UpdateAmmoUI() 
    {
        for (int i = 0; i < 6f; i++) 
        {
            if (i < ammo)
                { bulletImages[i].enabled = true; }
            else
                bulletImages[i].enabled = false;
        }
        // goes through all bullet UIs then enables each one based on the ammo variable
    }
}
