using UnityEngine;

public class LightControl : MonoBehaviour
{
    [SerializeField] private Light Light;

    public void On()
    {
        Light.enabled = true;
    }

    public void Off()
    {
        Light.enabled = false;
    }
}