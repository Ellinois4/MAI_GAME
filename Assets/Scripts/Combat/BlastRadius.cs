using UnityEngine;

public class BlastRadius : MonoBehaviour
{
    [SerializeField] float radius = 1.5f;
    [SerializeField] int damage = 3;

    void Start()
    {
        TriggerBlast();
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }

    void TriggerBlast()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider collider in colliders)
        {
            PlayerVitals playerVitals = collider.GetComponent<PlayerVitals>();

            if (!playerVitals)
            {
                continue;
            }

            playerVitals.ApplyDamage(damage);
            break;
        }
    }
}
