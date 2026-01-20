using UnityEngine;

public class EnemyPlane : MonoBehaviour
{
    private Rigidbody2D rb;

    public float speed = 3f;
    public float rotationSpeed = 200f;
    public GameObject gameManager;

    Transform playerPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerPosition = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        targetPlayer();
    }

    private void targetPlayer()
    {
        if (playerPosition == null)
        {
            return;
        }

        Vector2 direction = (playerPosition.position - transform.position).normalized;
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        float angle = Mathf.LerpAngle(rb.rotation, targetAngle, rotationSpeed * Time.deltaTime);

        rb.rotation = angle;
        rb.linearVelocity = transform.up * speed;
    }

    public void DestroyEnemy()
    {
        gameManager.GetComponent<GameManager>().UpdateScore(1000);
        Destroy(gameObject);
    }
}
