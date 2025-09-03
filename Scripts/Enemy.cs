using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject DestroyedVFX;
    [SerializeField] int hitPoints = 0;
    [SerializeField] int scoreValue = 100;


    Scoreboard scoreboard;

    void Start()
    {
        scoreboard = FindFirstObjectByType<Scoreboard>();
    }
    void OnParticleCollision(GameObject other)
    {
        ProcessHit();
    }

    private void ProcessHit()
    {
        hitPoints--;

        if (hitPoints <= 0)
        {
            scoreboard.IncreaseScore(scoreValue);
            Instantiate(DestroyedVFX, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
    }
}
