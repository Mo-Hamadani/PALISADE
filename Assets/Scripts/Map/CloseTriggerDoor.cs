using System.Collections;
using UnityEngine;

public class CloseTriggerDoor : MonoBehaviour
{
    public Door doorscript;
 
    private void OnTriggerEnter(Collider other)
    {
        doorscript.open = false;
        FindAnyObjectByType<TutorialDeathOpen>().StartCoroutine(FindAnyObjectByType<TutorialDeathOpen>().OpenTutorial());

    }
}
