using UnityEngine;

public class Sargent : MonoBehaviour
{
    Transform playerTransform;

    void Start()
    {
        playerTransform = FindAnyObjectByType<PlayerMovement>().transform;
    }

    void LateUpdate()
    {
        Vector3 target = playerTransform.position;
        target.y = transform.position.y;

        transform.LookAt(target);
    }
}