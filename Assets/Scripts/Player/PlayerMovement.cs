using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    //public variables
    public float camSensitivity = 1f;
    public float walkSpeed = 3f;
    public float runSpeed = 9f;
    public float crouchSpeed = 9f;
    public float acceleration = 20f;
    public float deceleration = 30f;
    public bool running = false;
    public bool crouching = false;
    public float crouchHeight = 0.6f;
    public float jumpHeight = 1f;
    public float extraGravity = 2f;
    public float maxStamina = 10f;
    public float stamina = 0f;
    public bool inventory = false;
    public GameObject leftHand;
    public AudioClip grabSound;

    //components
    AudioSource audioSource;
    Rigidbody rb;
    Camera camera;
    public CapsuleCollider capsule;
    public Transform cameraTransform;
    Animator leftHandAnim;

    //private variables
    float speed;
    float xRotation;
    float yRotation;
    Vector2 movementInput;
    float fov = 55;
    float runFov = 65f;
    float fovSpeed = 5f;
    float standHeight = 0f;
    Vector3 lastPos = Vector3.zero;
    bool jumpRequested = false;
    bool regenStamina = false;



    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        rb = GetComponent<Rigidbody>();
        camera = cameraTransform.GetComponent<Camera>();
        capsule = GetComponent<CapsuleCollider>();
        standHeight = capsule.height;
        leftHandAnim = leftHand.GetComponent<Animator>();


    }

    void Update()
    {
        //Camera
        Vector2 mouseDelta = Mouse.current.delta.ReadValue() * camSensitivity / 100;

        yRotation += mouseDelta.x;
        xRotation -= mouseDelta.y;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cameraTransform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);

        //stamina logic
        if (running)
        {
            stamina += Time.deltaTime;
            
            if (stamina > maxStamina)
            {
                running = false;
                regenStamina = true;
            }
        }
        else
        {
            stamina-=Time.deltaTime;
            stamina = Mathf.Max(stamina,0f);
            
            if (regenStamina && stamina == 0f)
            {
                regenStamina = false;
            }
        }


        //running
        if (Keyboard.current.shiftKey.isPressed && !regenStamina)
        {
            running = true;


            if (crouching)
            {
                if (canStandUp())
                {
                    crouching = false;
                    capsule.height = standHeight;

                }
                else
                {
                    crouching = true;
                    capsule.height = crouchHeight;
                    running = false;
                }
            }
        }

        if (Keyboard.current.shiftKey.wasReleasedThisFrame)
        {
            running = false;
        }

        //crouching
        if (Keyboard.current.cKey.wasPressedThisFrame ||
            (crouching && Keyboard.current.spaceKey.wasPressedThisFrame && lastPos.y == transform.position.y))
        {
            //uncrouch
            if (crouching && canStandUp())
            {
                crouching = false;
                capsule.height = standHeight;
                rb.position += Vector3.up * 0.1f;


            }
            //crouch
            else
            {
                crouching = true;
                capsule.height = crouchHeight;
            }
        }

        //set speeds
        if (crouching) { speed = crouchSpeed; }
        else if (running) { speed = runSpeed; }
        else { speed = walkSpeed; }

        //movement input
        float targetFov;
        movementInput = Vector2.zero;
        if (running)
        {
            if (Keyboard.current.wKey.isPressed) movementInput.y += 1f;
            if (Keyboard.current.sKey.isPressed) movementInput.y -= 0.5f;
            if (Keyboard.current.dKey.isPressed) movementInput.x += 0.8f;
            if (Keyboard.current.aKey.isPressed) movementInput.x -= 0.8f;

            targetFov = runFov;

        }
        else
        {
            if (Keyboard.current.wKey.isPressed) movementInput.y += 1f;
            if (Keyboard.current.sKey.isPressed) movementInput.y -= 1f;
            if (Keyboard.current.dKey.isPressed) movementInput.x += 1f;
            if (Keyboard.current.aKey.isPressed) movementInput.x -= 1f;

            targetFov = fov;
        }

        //Jump input

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpRequested = true;
        }

        lastPos = transform.position;

        camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, targetFov, fovSpeed * Time.deltaTime);
    }


    private void FixedUpdate()
    //fixed update used for physics
    {
        //cam movement input
        Quaternion yaw = Quaternion.Euler(0f, yRotation, 0f);
        rb.MoveRotation(yaw);

        //keyboard movement input 
        Vector3 movementDirection = yaw * new Vector3(movementInput.x, 0f, movementInput.y);
        Vector3 targetVelocity = Vector3.ClampMagnitude(movementDirection, 1f) * speed;

        Vector3 currentVelocity = rb.linearVelocity;
        Vector3 horizontalVelocity = new Vector3(currentVelocity.x, 0f, currentVelocity.z);


        float rate;
        if (movementInput != Vector2.zero)
        { rate = acceleration; }
        else
        { rate = deceleration; }

        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, rate * Time.fixedDeltaTime);

        //vertical velocity
        float verticalVelocity = currentVelocity.y;
        if (jumpRequested)
        {
            jumpRequested = false;
            if (canStandUp() && !crouching && isGrounded())
            {
                // uses physics equasion so that the jump height is how high the player jumps in meters
                float gravity = extraGravity + 9.8f;
                verticalVelocity = Mathf.Sqrt(2f * gravity * jumpHeight);
            }
        }
        //add downwards velocity
        rb.linearVelocity = new Vector3(horizontalVelocity.x, verticalVelocity, horizontalVelocity.z);
        rb.AddForce(Vector3.down * extraGravity, ForceMode.Acceleration);


    }

    bool canStandUp()
    {
        return !Physics.Raycast(capsule.bounds.center, Vector3.up, (standHeight / 2f) + 0.5f, ~0, QueryTriggerInteraction.Ignore);
    }

    //isgrounded
    public bool isGrounded()
    {
        return (Physics.Raycast(capsule.bounds.center, Vector3.down, capsule.bounds.extents.y + 0.1f,
                ~0, QueryTriggerInteraction.Ignore));
    }
    
    public IEnumerator UpdateLeftHand()
    {
        leftHandAnim.SetBool("Grabbing?", true);
        
        yield return new WaitForSeconds(.2f);
        audioSource.PlayOneShot(grabSound);
        leftHandAnim.SetBool("Grabbing?", false);

    }
}
