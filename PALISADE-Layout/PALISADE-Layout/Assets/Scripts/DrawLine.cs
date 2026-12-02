using UnityEngine;

public class DrawLine : MonoBehaviour
{
    public LineRenderer Line;

    public GameObject Turret;
    public GameObject Player;

    private FieldOfView fov;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fov = GetComponent<FieldOfView>();
        Line.positionCount = 2;
    }

    // Update is called once per frame
    void Update()
    {
        Line.SetPosition(0, Turret.transform.position);
        Line.SetPosition(1, Player.transform.position);

    }
}
