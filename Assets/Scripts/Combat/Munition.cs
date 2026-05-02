using UnityEngine;

public class Munition : MonoBehaviour
{
    [SerializeField] float speed = 30f;
    [SerializeField] GameObject projectileHitVFX;

    Rigidbody body;
    int impactDamage;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    void Start()
    {
        body.linearVelocity = transform.forward * speed;
    }

    public void Configure(int damage)
    {
        impactDamage = damage;
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerVitals playerVitals = other.GetComponent<PlayerVitals>();
        playerVitals?.ApplyDamage(impactDamage);
        Instantiate(projectileHitVFX, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
