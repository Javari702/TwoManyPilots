using UnityEngine;

public class PigMovementController : MonoBehaviour
{
    Rigidbody2D pigRB;
    float speed;
    Vector3 pigDir;

    void Start()
    {
        pigRB = GetComponent<Rigidbody2D>();
        speed = .2f;

        pigDir = new Vector3(Random.Range(-10, 10), Random.Range(-10, 10), 0);
        pigDir.Normalize();
        MovePig();

        Destroy(gameObject, 20);
    }

    void MovePig()
    {
        pigRB.linearVelocity = pigDir * speed * Time.deltaTime;
    }

}
