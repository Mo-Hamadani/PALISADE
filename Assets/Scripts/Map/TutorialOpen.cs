using System.Collections;
using UnityEngine;

public class TutorialOpen : MonoBehaviour
{
    Door doorscript;
    public float timer = 40f;
    void Start()
    {
        doorscript = GetComponent<Door>();
        StartCoroutine(OpenTutorial());
    }

    IEnumerator OpenTutorial()
    {
        yield return new WaitForSeconds(timer);
        doorscript.open = true;
    }    
}
