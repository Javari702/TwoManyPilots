using System.Collections;
using UnityEngine;

public class EnemyWeapons : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] GameObject projectileInstantiatePos;
    [SerializeField] GameObject player;
    [Header("Time")]
    [SerializeField] float timeBetweenShots;
    [SerializeField] float distanceToShoot;
    float distanceToPlayer;
    public bool hasNoWeapon;


    void Start()
    {
        player = GameObject.FindWithTag("Player");
        StartCoroutine(ShootProjectile());
    }

    void Update()
    {
        distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);
    }

    IEnumerator ShootProjectile()
    {
        while (true)
        {
            if (distanceToPlayer <= distanceToShoot && !hasNoWeapon)
            {
                Instantiate(projectilePrefab, projectileInstantiatePos.transform.position, transform.rotation);
                yield return new WaitForSeconds(timeBetweenShots);
            }
            else
            {
                yield return null;
             }
        }
    }

        
}
