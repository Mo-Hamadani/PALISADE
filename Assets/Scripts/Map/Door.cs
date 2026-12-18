using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Door : MonoBehaviour
{


    private float rotate = 0f;
    private float speed = 5f;
    public bool open = false;
    private Quaternion defaultRotate;

    void Start()
    {
        defaultRotate = transform.localRotation;
    }

    private void Update()
    {

        //rotate out
        if (open)
        {
            rotate = Mathf.Lerp(rotate, 90f, speed * Time.deltaTime);

        }
        else
        {
            rotate = Mathf.Lerp(rotate, 0f, speed * Time.deltaTime);

        }

        transform.localRotation = defaultRotate * Quaternion.Euler(0f,0f, rotate);
    }
}



