using UnityEngine;
using System.Collections.Generic;


public class CameraScript : MonoBehaviour
{
    public float bobAmount = 0.01f;
    public float bobSpeedWalk = 10;
    public float bobSpeedRun = 15;
    public float bobSmoothing = 10f;

    private float defaultX = 0f;
    private float defaultY = 0f;
    private float targetY = 0f;
    private float targetX = 0f;
    private float crouchHeight = 0f;
    private float CamHeight = 0f;
    private float CamTargetHeight = 0f;
    private float ShakeTimer;

    public List<AudioClip> footsteps;
    public AudioSource AudioSourceFootsteps;
    private bool footstepPlayed = false;
    private int lastFootstep = 0;


    Rigidbody playerRb;
    CapsuleCollider playerCapsule;
    PlayerMovement playerMovementScript;
    void Start()
    {
        defaultY = transform.localPosition.y;
        defaultX = transform.localPosition.x;
        CamHeight = defaultY;
        playerRb = GetComponentInParent<Rigidbody>();
        playerCapsule = GetComponentInParent<CapsuleCollider>();
        playerMovementScript = GetComponentInParent<PlayerMovement>();
        crouchHeight = playerMovementScript.crouchHeight;

    }

    void Update()
    {

        //crouch height
        if (playerMovementScript.crouching)
        { CamTargetHeight = crouchHeight - 0.5f; }
        else
        { CamTargetHeight = defaultY; }

        CamHeight = Mathf.Lerp(CamHeight, CamTargetHeight, 25f * Time.deltaTime);

        //Headbob
        Vector3 currentPos = transform.localPosition;

        Vector3 velocity = playerRb.linearVelocity;
        velocity.y = 0;
        float bobHeight = 0f;

        if (playerMovementScript.crouching) { bobHeight = velocity.magnitude * bobAmount * .7f; }
        else { bobHeight = velocity.magnitude * bobAmount; }


        if (playerMovementScript.running)
        { bobHeight = bobHeight * Mathf.Sin(Time.time * bobSpeedRun); }
        else
        { bobHeight = bobHeight * Mathf.Sin(Time.time * bobSpeedWalk); }


        targetY = CamHeight + bobHeight;
        if (playerMovementScript.isGrounded())
        {
            currentPos.y = Mathf.Lerp(currentPos.y, targetY, bobSmoothing * Time.deltaTime);
        }
        else
        {
            currentPos.y = Mathf.Lerp(currentPos.y, currentPos.y, bobSmoothing * Time.deltaTime);
        }


        if (ShakeTimer > 0f)
        {
            if (targetX < 0f)
            {
                targetX = 3f;
            }
            else
            {
                targetX = -3f;
            }
            currentPos.x = Mathf.Lerp(currentPos.x, defaultX + targetX, 1.5f * Time.deltaTime);
            ShakeTimer -= Time.deltaTime;
        }
        else
        {
            currentPos.x = Mathf.Lerp(currentPos.x, defaultX, 1.5f * Time.deltaTime);
        }

        transform.localPosition = currentPos;

        if (bobHeight <= -0.01f && (velocity.magnitude > 0.2f))
        {
            if (!footstepPlayed)
            {

                int footstep = footstep = Random.Range(0, footsteps.Count);
            
                while (footstep == lastFootstep)
                    footstep = Random.Range(0, footsteps.Count);

                AudioClip randomFootstep = footsteps[footstep];
                AudioSourceFootsteps.PlayOneShot(randomFootstep,0.3f);
                footstepPlayed = true;
                lastFootstep = footstep;
            }

        }
        if (bobHeight > 0f)
        {
            footstepPlayed = false;
        }
            
        
    }

    public void ScreenShake()
    {
        ShakeTimer = 0.2f;
    }
}