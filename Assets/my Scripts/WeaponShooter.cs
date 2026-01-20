using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class WeaponShooter : MonoBehaviour
{
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] GameObject projectileInstantiatePos;
    KeyCode shootButton;
    Rigidbody2D playerRB;
    float angleDeg;
    private PlayerStats playerStats;

    void Start()
    {
        shootButton = KeyCode.Space;
        playerRB = this.GetComponent<Rigidbody2D>();
        playerStats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        if (playerStats.getAmmoCount() > 0 && Input.GetKeyDown(shootButton))
        {
            ShootProjectile();
            playerStats.useAmmo(1);
        }
    }

    void ShootProjectile()
    {
        Instantiate(projectilePrefab, projectileInstantiatePos.transform.position, transform.rotation);
        // Debug.Log("launched at angle: " + angleDeg);
    }

    public KeyCode getShootButton()
    {
        return shootButton;
    }

}
