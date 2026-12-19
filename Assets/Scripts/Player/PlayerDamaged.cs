using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDamaged : MonoBehaviour
{
    public bool IsDamaged = false;
    public GameObject ScreenEffect;
    GameObject ScreenClone;
    Rigidbody PlayerBody;
    float InvincibilityTimer;
    public AudioClip HeartSound;
    public GameObject DeathScreenUI;

    bool IsDead = false;
    AudioSource AudioPlayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioPlayer = GetComponent<AudioSource>(); //find audioplayer and set sound to heartbeat
        AudioPlayer.clip = HeartSound;
        PlayerBody = GetComponent<Rigidbody>();
        Time.timeScale = 1f; //makes sure the game isnt frozen after restart
    }

    // Update is called once per frame
    void Update()
    {
        if(InvincibilityTimer > 0)
        {
            InvincibilityTimer -= Time.deltaTime; //decrease timer
        }
    }

    private void OnCollisionEnter(Collision collision) //on collision
    {
        if (IsDead) return; //if already dead, ignore everything
        if (InvincibilityTimer > 0) return; //ignore hits when invincible

        if (collision.gameObject.layer == 31) //if collider is on enemy layer
        {
             
            Debug.Log("Hit");

            if (IsDamaged == true) //if player is already damaged
            {
                //SceneManager.LoadScene(""); //load death screen
                Die();//second hit
            }
            else
            {
                InvincibilityTimer = 2f; //start invincibility
                IsDamaged = true; //set damaged to true
                var Camera = GetComponentInChildren<CameraScript>(); //shake camera
                Camera.ScreenShake();
                ScreenClone = (GameObject)Instantiate(ScreenEffect); //create screen effect
                AudioPlayer.Play();
            }
        }

    }

    void Die()
    {
        IsDead = true;
        Debug.Log("RIP");

        AudioPlayer.Stop();
        DeathScreenUI.SetActive(true); // Show death menu
        Cursor.lockState = CursorLockMode.None; //give the mouse for buttons
        Cursor.visible = true;
        Time.timeScale = 0f; //freeze game behind menu
    }
    public void heal() //public subroutine that heals player (using sunny's healing code)
    {
        if (IsDamaged)
        {
            if (IsDamaged && !IsDead)
            {
                IsDamaged = false; //heals player
                Destroy(ScreenClone); //removes screen effect
                AudioPlayer.Stop();
            }
        }
    }
}
