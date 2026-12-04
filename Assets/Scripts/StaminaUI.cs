using UnityEngine;
using UnityEngine.UI;

public class StaminaUI : MonoBehaviour
{
    PlayerMovement playerMovementScript;
    float stamina = 0f;
    float maxStamina = 10f;
    float lastStam = -1f;
    Image stam1;
    Image stam2;
    Image stam3;
    Image stam4;
    void Start()
    {
        playerMovementScript = FindAnyObjectByType<PlayerMovement>();
        stam1 = transform.Find("1").GetComponent<Image>();
        stam2 = transform.Find("2").GetComponent<Image>();
        stam3 = transform.Find("3").GetComponent<Image>();
        stam4 = transform.Find("4").GetComponent<Image>();

        maxStamina = playerMovementScript.maxStamina;

    }

    void Update()
    {
        stamina = playerMovementScript.stamina;
        float ratio = 1 - (stamina / maxStamina);
        if (stamina != lastStam)
        {
            if (ratio <= .1f)
            {
                stam1.enabled = false;
                stam2.enabled = false;
                stam3.enabled = false;
                stam4.enabled = false;
            }
            else if (ratio > .1f && ratio < .35f)
            {
                stam1.enabled = true;
                stam2.enabled = false;
                stam3.enabled = false;
                stam4.enabled = false;
            }
            else if (ratio >= .35f && ratio < .6f)
            {
                stam1.enabled = false;
                stam2.enabled = true;
                stam3.enabled = false;
                stam4.enabled = false;
            }
            else if (ratio >= .6f && ratio < .85f)
            {
                stam1.enabled = false;
                stam2.enabled = false;
                stam3.enabled = true;
                stam4.enabled = false;
            }
            else if (ratio >= .85f)
            {
                stam1.enabled = false;
                stam2.enabled = false;
                stam3.enabled = false;
                stam4.enabled = true;
            }
        }
        lastStam = stamina;

    }
}
