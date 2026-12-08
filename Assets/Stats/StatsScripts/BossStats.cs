using UnityEngine;

[CreateAssetMenu(fileName = "BossStats", menuName = "Game/Boss Stats")]
public class BossStats : ScriptableObject
{
    [Header("Health")]
    public int maxHp = 20;
    public int bulletDamage = 2;        // damage one player bullet deals to the boss

    [Header("Attack")]
    public float firstShotDelay = 1f;   // seconds before the first volley
    public float shotInterval = 3f;     // seconds between volleys
    public int phase2Hp = 10;           // at or below this HP the boss fires more bullets
    public int bulletsPhase1 = 3;
    public int bulletsPhase2 = 5;
    public float distance = 0.4f;       // vertical gap between bullets in a volley
    public float muzzleOffset = 1.5f;   // how far in front of the boss bullets appear
}
