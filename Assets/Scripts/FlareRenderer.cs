using System.Collections;
using UnityEngine;


public class FlareRenderer : MonoBehaviour
{
    public Sprite flare;

    private PlayerMovement playerMovementScript;
    private Transform playerTransform;
    private Transform flareTransform;
    float noiseOffset;

    void Start()
    {
        playerMovementScript = FindAnyObjectByType<PlayerMovement>();
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        playerTransform = playerMovementScript.transform;
        flareTransform = transform.parent;
        
        spriteRenderer.enabled = false;

        StartCoroutine(VisibleFlare(spriteRenderer));


    }

    void LateUpdate()
    {
        //sprite always faces the player
        Vector3 yawRotate = playerTransform.position;
        yawRotate.y += 1f;

        transform.LookAt(yawRotate);

        //Rotate sprite Randomly
        float rotationOffset = Mathf.PerlinNoise(Time.time * 15f, noiseOffset) * 50f;
        float scaleOffset = 0.5f + Mathf.PerlinNoise(Time.time * 7f, noiseOffset) * 2f;

        transform.Rotate(0f,0f,rotationOffset);
        transform.localScale = (Vector3.one * scaleOffset);
    }

    IEnumerator VisibleFlare(SpriteRenderer spriteRenderer)
    {
        yield return new WaitForSeconds(0.15f);
        spriteRenderer.enabled = true;

    }
}
