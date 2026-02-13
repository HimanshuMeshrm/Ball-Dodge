using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject Player;
    public GameObject Camera;
    public Vector3 offset;
    void LateUpdate()
    {
        Camera.transform.position = Player.transform.position + offset;
    }
}
