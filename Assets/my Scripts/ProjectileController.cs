using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    public int projectileDamage;
    private int secondsAlive;
    [SerializeField] Rigidbody2D projectileRB;
    public int projectileSpeed;

    void Start()
    {
        secondsAlive = 3;
        projectileRB = this.GetComponent<Rigidbody2D>();

        MoveProjectile();

        Destroy(gameObject, secondsAlive);
    }

    void MoveProjectile()
    {
        projectileRB.linearVelocity = transform.up * projectileSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerStats objectStats = collision.GetComponent<PlayerStats>();
        if (objectStats != null)
        {
            objectStats.takeDamage(projectileDamage);
            Destroy(gameObject);
        }

    }

    public int getProjectileDamage()
    {
        return projectileDamage;
    }
}
