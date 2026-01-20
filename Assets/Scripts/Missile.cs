using UnityEngine;

public class Missile : MonoBehaviour
{
    private Rigidbody2D rb;

    public float speed = 3f;
    public float rotationSpeed = 200f;
    public int damage;

    Transform objectPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("spawned missile");
        rb = GetComponent<Rigidbody2D>();
        objectPosition = GameObject.FindWithTag("Enemy").transform;
    }

    // Update is called once per frame
    void Update()
    {
        targetObject();
    }

    private void targetObject()
    {
        if (objectPosition == null)
        {
            return;
        }

        Vector2 direction = (objectPosition.position - transform.position).normalized;
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        float angle = Mathf.LerpAngle(rb.rotation, targetAngle, rotationSpeed * Time.deltaTime);

        rb.rotation = angle;
        rb.linearVelocity = transform.up * speed;
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerStats objectStats = collision.GetComponent<PlayerStats>();
        if (collision.gameObject.CompareTag("Enemy") && objectStats != null)
        {
            objectStats.takeDamage(damage);
            Destroy(gameObject);
        }
        
    }
}
