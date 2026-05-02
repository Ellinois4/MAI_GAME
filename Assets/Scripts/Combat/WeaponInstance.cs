using Cinemachine;
using UnityEngine;

public class WeaponInstance : MonoBehaviour
{
    [SerializeField] ParticleSystem muzzleFlash;
    [SerializeField] LayerMask interactionLayers;

    CinemachineImpulseSource impulseSource;

    void Awake()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    public void Fire(WeaponDefinition weaponDefinition)
    {
        muzzleFlash.Play();
        impulseSource.GenerateImpulse();

        RaycastHit hitInfo;

        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hitInfo, Mathf.Infinity, interactionLayers, QueryTriggerInteraction.Ignore))
        {
            Instantiate(weaponDefinition.ImpactEffect, hitInfo.point, Quaternion.identity);
            HostileVitals hostileVitals = hitInfo.collider.GetComponentInParent<HostileVitals>();
            hostileVitals?.ApplyDamage(weaponDefinition.ImpactDamage);
        }
    }
}
