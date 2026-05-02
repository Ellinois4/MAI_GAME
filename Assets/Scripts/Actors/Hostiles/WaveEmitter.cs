using System.Collections;
using UnityEngine;

public class WaveEmitter : MonoBehaviour
{
    [SerializeField] GameObject robotPrefab;
    [SerializeField] float spawnTime = 5f;
    [SerializeField] Transform spawnPoint;

    PlayerVitals playerVitals;

    void Start()
    {
        playerVitals = FindAnyObjectByType<PlayerVitals>();
        StartCoroutine(EmitLoop());
    }

    IEnumerator EmitLoop()
    {
        while (playerVitals)
        {
            Instantiate(robotPrefab, spawnPoint.position, transform.rotation);
            yield return new WaitForSeconds(spawnTime);
        }
    }
}
