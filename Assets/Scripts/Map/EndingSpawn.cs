using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingSpawn : MonoBehaviour
{
    public GameObject enemy;
    public Door door;
    public AudioClip growl;
    bool spawned = false;
    public Vector3 spawnLocation;

    private void OnTriggerEnter(Collider other)
    {
        if (!spawned)
        {
            Instantiate(enemy, spawnLocation, Quaternion.identity);
            spawned = true;

            door.open = false;

            FindAnyObjectByType<Shooting>().enabled = false;

            FindAnyObjectByType<PlayerMovement>().walkSpeed = 0f;
            FindAnyObjectByType<PlayerMovement>().runSpeed = 0f;
            FindAnyObjectByType<PlayerMovement>().crouchSpeed = 0f;
            FindAnyObjectByType<PlayerMovement>().GetComponent<AudioSource>().PlayOneShot(growl, 5f);

            StartCoroutine(LoadMainMenu());
        }
    }

    IEnumerator LoadMainMenu()
    {
        yield return new WaitForSeconds(5f);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(0);
    }
}