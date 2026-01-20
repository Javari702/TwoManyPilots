using UnityEngine;

public class CloudMovement : MonoBehaviour
{
    void Start()
    {
    }

    void Update()
    {
        transform.position -= transform.right * Time.deltaTime;

        if (transform.position.x < -30)
        {
            Destroy(this.gameObject);
        }

    }
}
