using UnityEngine;

public class HostileVitals : MonoBehaviour
{
    [SerializeField] GameObject robotExplosionVFX;
    [SerializeField] int startingHealth = 3;

    int healthPoints;
    LevelDirector levelDirector;

    void Awake()
    {
        healthPoints = startingHealth;
    }

    void Start()
    {
        levelDirector = FindAnyObjectByType<LevelDirector>();
        levelDirector.ReportEnemyDelta(1);
    }

    public void ApplyDamage(int amount)
    {
        healthPoints -= amount;

        if (healthPoints <= 0)
        {
            levelDirector.ReportEnemyDelta(-1);
            Detonate();
        }
    }

    public void Detonate()
    {
        Instantiate(robotExplosionVFX, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
