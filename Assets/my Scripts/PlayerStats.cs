using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] AmmoBar bullets;
    public int maxHealth = 100;
    GameManager gameManager;
    private int currentHealth;

    [SerializeField] HealthBar health;

    void Start()
    {
        currentHealth = maxHealth;
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        if (this.CompareTag("Player")) health.setMaxHealth(currentHealth);
    }

    void Update()
    {
        //if (!this.CompareTag("Player") && Input.GetKeyDown("l")) useAmmo();
        healthEmpty();
    }

    public void takeDamage(int damage)
    {
        currentHealth -= damage;
        if (damage == -1) currentHealth = 0;
        if (currentHealth > maxHealth) { currentHealth = maxHealth; }
        if (this.CompareTag("Player")) health.setHealth(currentHealth);
    }

    private void healthEmpty()
    {
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
            if (this.CompareTag("Player")) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            else gameManager.GetComponent<GameManager>().UpdateScore(1000);
        }
    }

    public void useAmmo(int ammoVal = 1)
    {
        bullets.setAmmo(ammoVal);
    }

    public int getAmmoCount()
    {
        return bullets.getCurrentAmmo();
    }
}
