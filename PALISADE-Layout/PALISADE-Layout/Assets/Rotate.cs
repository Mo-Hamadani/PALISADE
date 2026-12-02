using UnityEngine;

public class Rotate : MonoBehaviour
{
    private int RotationDirection = 1;
    private int Count = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Count++;
        if (Count > 250)
        {
            RotationDirection *= -1;
            Count = 0;
        }
        transform.Rotate(0, 10 * Time.deltaTime * RotationDirection , 0);
            
        
    }

}

