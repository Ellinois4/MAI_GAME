using System.Collections;
using UnityEngine;

public class SentryGun : MonoBehaviour
{
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] Transform turretHead;
    [SerializeField] Transform playerTargetPoint;
    [SerializeField] Transform projectileSpawnPoint;
    [SerializeField] float fireRate = 2f;
    [SerializeField] int damage = 2;
    [SerializeField] float projectileSpeed = 30f;
    [SerializeField] float velocitySmoothing = 12f;
    [SerializeField] float maxLeadTime = 3f;

    PlayerVitals playerVitals;
    Vector3 lastTargetPosition;
    Vector3 targetVelocity;
    bool hasLastSample;

    void Start()
    {
        playerVitals = FindAnyObjectByType<PlayerVitals>();
        if (playerTargetPoint)
        {
            lastTargetPosition = playerTargetPoint.position;
            hasLastSample = true;
        }
        StartCoroutine(FireLoop());
    }

    void Update()
    {
        if (!playerTargetPoint)
        {
            return;
        }

        Vector3 currentPosition = playerTargetPoint.position;

        if (hasLastSample && Time.deltaTime > 0f)
        {
            Vector3 instantVelocity = (currentPosition - lastTargetPosition) / Time.deltaTime;
            float smoothing = 1f - Mathf.Exp(-velocitySmoothing * Time.deltaTime);
            targetVelocity = Vector3.Lerp(targetVelocity, instantVelocity, smoothing);
        }

        lastTargetPosition = currentPosition;
        hasLastSample = true;

        turretHead.LookAt(PredictAimPoint(turretHead.position, currentPosition));
    }

    IEnumerator FireLoop()
    {
        while (playerVitals)
        {
            yield return new WaitForSeconds(fireRate);

            if (!playerTargetPoint)
            {
                continue;
            }

            Vector3 spawnPosition = projectileSpawnPoint.position;
            Vector3 aimPoint = PredictAimPoint(spawnPosition, playerTargetPoint.position);

            Munition munition = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity).GetComponent<Munition>();
            munition.transform.rotation = Quaternion.LookRotation(aimPoint - spawnPosition);
            munition.Configure(damage);
        }
    }

    Vector3 PredictAimPoint(Vector3 origin, Vector3 currentTarget)
    {
        if (projectileSpeed <= 0f)
        {
            return currentTarget;
        }

        Vector3 toTarget = currentTarget - origin;
        float a = Vector3.Dot(targetVelocity, targetVelocity) - projectileSpeed * projectileSpeed;
        float b = 2f * Vector3.Dot(toTarget, targetVelocity);
        float c = Vector3.Dot(toTarget, toTarget);

        float interceptTime;

        if (Mathf.Abs(a) < 0.0001f)
        {
            if (Mathf.Abs(b) < 0.0001f)
            {
                return currentTarget;
            }
            interceptTime = -c / b;
        }
        else
        {
            float discriminant = b * b - 4f * a * c;

            if (discriminant < 0f)
            {
                return currentTarget;
            }

            float sqrtDiscriminant = Mathf.Sqrt(discriminant);
            float t1 = (-b - sqrtDiscriminant) / (2f * a);
            float t2 = (-b + sqrtDiscriminant) / (2f * a);
            interceptTime = SelectInterceptTime(t1, t2);
        }

        if (interceptTime <= 0f || interceptTime > maxLeadTime)
        {
            return currentTarget;
        }

        return currentTarget + targetVelocity * interceptTime;
    }

    static float SelectInterceptTime(float a, float b)
    {
        if (a > 0f && b > 0f)
        {
            return Mathf.Min(a, b);
        }
        return Mathf.Max(a, b);
    }
}
