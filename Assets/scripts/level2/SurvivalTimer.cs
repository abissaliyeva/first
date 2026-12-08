using UnityEngine;

public class SurvivalTimer : MonoBehaviour
{
    public PlayerStats playerStats;
    private float goal;
    
    public Animator animator;
    float t;
    void Awake() { if (playerStats) goal = playerStats.goal; }
    public bool won;
    bool coinCollected = false;

    void Update()
    {
        t += Time.deltaTime; 
        coinCollected = GameObject.FindObjectOfType<Player2D>().coinCollected;
        if (!won && t >= goal && coinCollected)
        {
            won = true;
            animator.SetBool("IsEnd", true);
            Debug.Log("YOU WIN!");
        }
    }
}
