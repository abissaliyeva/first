using UnityEngine;

public class Shooter : MonoBehaviour
{
    public PlayerStats PlayerStats;
    [SerializeField] private GameObject bulletPrefab;
    
    private float cooldown = 0.3f;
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
            if (bulletPrefab == null)
            {
                Debug.LogError("Shooter on " + name + ": Bullet Prefab is not assigned", this);
                return;
            }

            nextShot = Time.time + cooldown;
            audioSource.PlayOneShot(audioClip);
            
            Quaternion rot = sr.flipX ? Quaternion.Euler(0, 0, 180) : Quaternion.identity;
            Instantiate(bulletPrefab, transform.position, rot);
    }
}