using UnityEngine;

[RequireComponent(typeof(AmbientZone))]
public class ZoneTrigger : MonoBehaviour
{
    private AmbientZone zone;
    private void Awake() => zone = GetComponent<AmbientZone>();

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) AmbientManager.Instance.EnterZone(zone);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) AmbientManager.Instance.ExitZone(zone);
    }
}