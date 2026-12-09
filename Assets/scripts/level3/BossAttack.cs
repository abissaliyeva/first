using UnityEngine;
using System.Collections;

public class BossAttack : MonoBehaviour
{
    public BossStats bossStats;
    public GameObject bulletPrefab;

    void Start() { StartCoroutine(AttackLoop()); }

    void Shoot()
    {
        int hp = GetComponent<Boss>().hp;
        int bulletCount = hp > bossStats.phase2Hp ? bossStats.bulletsPhase1 : bossStats.bulletsPhase2;

        MusicManager.EnemyFire();

        for (int i = 0; i < bulletCount; i++)
        {
            float y = (i - (bulletCount - 1) / 2f) * bossStats.distance;

            Vector3 position = transform.position
                + Vector3.left * bossStats.muzzleOffset
                + Vector3.up * y;

            Pools.Spawn(bulletPrefab, position, Quaternion.Euler(0, 0, 180));
        }
    }

    IEnumerator AttackLoop()
    {
        yield return new WaitForSeconds(0.5f);
        while (true)
        {
            MusicManager.Instance.PlayEnemyWindup();
            yield return new WaitForSeconds(0.5f);
            Shoot();
            MusicManager.Instance.PlayEnemyFire();
            yield return new WaitForSeconds(2.5f);
        }
    }
}
