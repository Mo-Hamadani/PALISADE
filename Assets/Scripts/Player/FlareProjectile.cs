using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;


public class FlareProjectile : MonoBehaviour
{
    private bool stuck = false;
    float noiseOffset;
    SphereCollider flareCollider;
    Rigidbody rb;
    PlayerMovement playerMovementScript;
    Light flareLight;
    List<GameObject> turrets;
    List<Door> doors;

    CapsuleCollider playerCapsule;
    void Awake()
    {
        flareCollider = GetComponent<SphereCollider>();
        flareLight = GetComponentInChildren<Light>();
        rb = GetComponent<Rigidbody>();
        playerMovementScript = FindAnyObjectByType<PlayerMovement>();
        playerCapsule = playerMovementScript.capsule;

        Destroy(gameObject, 5f);
        Physics.IgnoreCollision(flareCollider, playerCapsule);
        rb.isKinematic = false;
        noiseOffset = Random.Range(0f, 100);

    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(Time.time * 20f, noiseOffset);
        flareLight.intensity = 3f * (0.1f + noise * 3f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!stuck)
        {
            stuck = true;
            //flareCollider.enabled = false;
            //Destroy(rb);
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;

            if (collision.collider.CompareTag("Enemy"))
            {

                //transform.SetParent(collision.collider.transform, true);
                Debug.Log("ENEMY HIT");
            }
            
            else if (collision.collider.CompareTag("Panel"))
            {

                transform.SetParent(collision.collider.transform, true);
                Debug.Log("PANEL HIT");
                Destroy(collision.collider.gameObject,1.5f);
                turrets = collision.collider.GetComponent <PanelLink>().turrets;
                doors = collision.collider.GetComponent<PanelLink>().doors;

                foreach (GameObject turret in turrets)
                {
                    turret.GetComponent<TurretAim>().enabled = false;
                    turret.GetComponent<Bullet>().enabled = false;
                    turret.GetComponent<LightControl>().enabled = false;
                }
                
                foreach (Door door in doors)
                {
                    door.open = true;
                }
            }
            }

            else
            {
                //transform.SetParent(collision.transform, true);
            }

        }
    }

