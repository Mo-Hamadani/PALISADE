using System.Collections;
using UnityEngine;

public class TutorialDeathOpen : MonoBehaviour
{
    Door doorscript;
    public float timer = 30f;
    void Start()
    {
        doorscript = GetComponent<Door>();
    }

    public IEnumerator OpenTutorial()
    {
        yield return new WaitForSeconds(timer);
        doorscript.open = true;
    }    
}
