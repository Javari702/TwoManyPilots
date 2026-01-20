using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{

    private PlayerStats player;


    public void OnDeath()
    {
        Destroy(gameObject);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Pig") { Debug.Log("ACHIEVEMENT: When Pigs Fly"); player.takeDamage(-1); }

        else if (collision.gameObject.GetComponent<EnemyController>() != null)
        {
            //int projectileDamage = collision.gameObject.GetComponent<ProjectileController>().getProjectileDamage();
            PlayerStats enemyStats = collision.gameObject.GetComponent<PlayerStats>();
            if (enemyStats != null) { enemyStats.takeDamage(50); }
            player.takeDamage(50);
        }
    }

    void Start()
    {
        player = GetComponent<PlayerStats>();
    }

    void Update()
    {
        
    }
}
