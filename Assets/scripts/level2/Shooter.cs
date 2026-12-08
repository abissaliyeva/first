using UnityEngine;

public class Shooter : MonoBehaviour
{
    public PlayerStats PlayerStats;
    [SerializeField] private GameObject bulletPrefab;
    
    private float cooldown;
    public AudioClip audioClip;
    float nextShot;
    private AudioSource audioSource;

    SpriteRenderer sr;

    void Awake(){
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        cooldown = PlayerStats.cooldown;
    }

    public void Shoot()
    {
            if (Time.time < nextShot) return;   // cooldown from PlayerStats
            if (bulletPrefab == null)
            {
                Debug.LogError("Shooter on " + name + ": Bullet Prefab is not assigned", this);
                return;
            }

            nextShot = Time.time + cooldown;
            if (audioSource && audioClip) audioSource.PlayOneShot(audioClip);
            
            Quaternion rot = sr.flipX ? Quaternion.Euler(0, 0, 180) : Quaternion.identity;
            Instantiate(bulletPrefab, transform.position, rot);
    }
}