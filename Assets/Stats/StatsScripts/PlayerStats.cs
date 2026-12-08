using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Game/Player Stats")]
public class PlayerStats : ScriptableObject
{
    public float speed = 7f;
    public float jumpForce = 6f;

    public int hp = 3;

    public float cooldown = 0.3f;

    public float goal = 10f;

    [Header("Damage feedback")]
    public int invincibleBlinks = 10;       // how many times the sprite blinks after a hit
    public float blinkInterval = 0.2f;      // seconds per blink (invincible for blinks * interval)
    public float deathRestartDelay = 0.8f;  // seconds between dying and the level restarting
    public float messageSeconds = 2f;       // how long on-screen hint messages stay
}
