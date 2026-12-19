using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class Inventory : MonoBehaviour
{
    public bool open = false;
    public float speed = 10f;
    public GameObject syringe;
    public PlayerDamaged playerDamagedScript;
    float YPosition = 0f;
    float startY = 0f;

    public bool hasSyringe = true;

    void Start()
    {
        startY = transform.position.y - 500f;
        transform.position = new Vector3(transform.position.x, startY, transform.position.z);
        syringe.GetComponent<Image>().enabled = hasSyringe;

    }

    void Update()
    {
        YPosition = transform.position.y;
        //Inventory
        if (Keyboard.current.tabKey.isPressed)
        {
            open = true;
            //raise UI
        }
        else if (Keyboard.current.tabKey.wasReleasedThisFrame)
        {
            open = false;
            //Lower UI
        }


        if (Mouse.current.leftButton.wasPressedThisFrame && open && playerDamagedScript.IsDamaged && hasSyringe)
        {
            syringe.GetComponent<Image>().enabled = false;
            playerDamagedScript.heal();
            hasSyringe = false;

        }

        float targetY;

        if (open)
        {
            targetY  = Mathf.Lerp(YPosition, startY + 500f, speed * Time.deltaTime);

        }
        else
        {
            targetY = Mathf.Lerp(YPosition, startY, speed * Time.deltaTime);

        }

        
        transform.position = new Vector3 (transform.position.x, targetY, transform.position.z);
    }

    public void SyringePickup()
    {
        syringe.GetComponent<Image>().enabled = true;
        hasSyringe = true;
    }
}
