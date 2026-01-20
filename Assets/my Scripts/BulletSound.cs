using UnityEngine;

public class BulletSound : MonoBehaviour
{
    [SerializeField] AudioClip[] pewpewSounds;
    AudioSource audioSource;
    WeaponShooter weaponShooter;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        weaponShooter = gameObject.GetComponent<WeaponShooter>();
    }

    void Update()
    {
        if (Input.GetKeyDown(weaponShooter.getShootButton()))
        {
            PlayPewPew();
        }
    }

    void PlayPewPew()
    {
        int clipNum = Random.Range(0, pewpewSounds.Length);
        audioSource.clip = pewpewSounds[clipNum];
        audioSource.Play();
    }
}
