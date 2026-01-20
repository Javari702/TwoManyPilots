using UnityEngine;

public class Pickup : MonoBehaviour
{
    public bool isHealth;
    public bool isMissile;
    public int val;
    Transform playerPosition;
    public GameObject missilePrefab;

    void OnTriggerEnter2D(Collider2D collision)
    {
        playerPosition = GameObject.FindWithTag("Player").transform;
        PlayerStats objectStats = collision.GetComponent<PlayerStats>();
        if (collision.gameObject.CompareTag("Player"))
        {
            if (isHealth) objectStats.takeDamage(-val);
            if (!isHealth && !isMissile) objectStats.useAmmo(-val);
            if (isMissile) Instantiate(missilePrefab, playerPosition.position, playerPosition.rotation);
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
