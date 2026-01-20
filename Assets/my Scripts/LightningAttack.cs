using UnityEngine;

public class LightningAttack : MonoBehaviour
{
    private float lastTimeLightning = 0f;

    [SerializeField] GameObject lightning;
    [SerializeField] float distance = 100000000f;
    [SerializeField] int chanceOfLightning;
    AudioSource lightningSound;

    GameObject player;


    void Start()
    {
        player = GameObject.FindWithTag("Player");
        lightningSound = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (ableToShoot() && (lastTimeLightning + 3 / 1) < Time.time)
        {
            int lightningNum = Random.Range(0, chanceOfLightning);
            if (lightningNum == 0)
            {
                lastTimeLightning = Time.time;
                shootLightning();
                lightningSound.Play();
            }
        }
    }

    private void shootLightning()
    {
        Vector3 direction = player.transform.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        Quaternion rotation = Quaternion.Euler(0, 0, angle);
        Instantiate(lightning, transform.position + direction.normalized , rotation);
    }
    

    private bool ableToShoot()
    {
        if(Vector3.Distance(transform.position, player.transform.position) < distance){
            return true;
        }
        else{
            return false;
        }
    }
}
