using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] GameObject ship;

    void Start()
    {
        
    }

    void Update()
    {
        Vector3 newCameraPos = new Vector3(ship.transform.position.x, ship.transform.position.y, -5);
        transform.position = newCameraPos;
    }
    

}
