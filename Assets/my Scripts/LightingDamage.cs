using Unity.VisualScripting;
using UnityEngine;

public class LightingDamage : MonoBehaviour
{
    void Start()
    {
        Destroy(gameObject, 1.5f);
    }

    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
                PlayerStats player = other.GetComponent<PlayerStats>();

                if (player != null)
                {
                    player.takeDamage(50);
                }
            
        }
    }
}
