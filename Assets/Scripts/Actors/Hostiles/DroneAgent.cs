using StarterAssets;
using UnityEngine;
using UnityEngine.AI;

public class DroneAgent : MonoBehaviour
{
    const string PlayerTag = "Player";

    FirstPersonController playerController;
    NavMeshAgent navAgent;

    void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        playerController = FindAnyObjectByType<FirstPersonController>();
    }

    void Update()
    {
        if (!playerController)
        {
            return;
        }

        navAgent.SetDestination(playerController.transform.position);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(PlayerTag))
        {
            HostileVitals hostileVitals = GetComponent<HostileVitals>();
            hostileVitals.Detonate();
        }
    }
}
