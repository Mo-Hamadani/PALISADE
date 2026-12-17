using UnityEngine;

public class AddCollision : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() 
    {
    var allDescendents = GetComponentsInChildren<Transform>();
    foreach (var t in allDescendents) 
    {
        t.gameObject.AddComponent<BoxCollider>();
    }
}
    // Update is called once per frame
    void Update()
    {
        
    }
}
