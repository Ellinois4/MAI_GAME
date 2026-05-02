using UnityEngine;

[CreateAssetMenu(fileName = "WeaponDefinition", menuName = "Combat/Weapon Definition")]
public class WeaponDefinition : ScriptableObject
{
    [SerializeField] GameObject weaponPrefab;
    [SerializeField] int Damage = 1;
    [SerializeField] float FireRate = .5f;
    [SerializeField] GameObject HitVFXPrefab;
    [SerializeField] bool isAutomatic = false;
    [SerializeField] bool CanZoom = false;
    [SerializeField] float ZoomAmount = 10f;
    [SerializeField] float ZoomRotationSpeed = .3f;
    [SerializeField] int MagazineSize = 12;

    public GameObject Prefab => weaponPrefab;
    public int ImpactDamage => Damage;
    public float Cooldown => FireRate;
    public GameObject ImpactEffect => HitVFXPrefab;
    public bool Automatic => isAutomatic;
    public int ClipSize => MagazineSize;
    public WeaponZoomConfig Zoom => new WeaponZoomConfig(CanZoom, ZoomAmount, ZoomRotationSpeed);
}

public readonly struct WeaponZoomConfig
{
    public bool Enabled { get; }
    public float FieldOfView { get; }
    public float RotationSpeed { get; }

    public WeaponZoomConfig(bool enabled, float fieldOfView, float rotationSpeed)
    {
        Enabled = enabled;
        FieldOfView = fieldOfView;
        RotationSpeed = rotationSpeed;
    }
}
