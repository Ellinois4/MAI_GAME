using UnityEngine;

public abstract class WorldItem : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 100f;

    const string PlayerTag = "Player";

    void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(PlayerTag))
        {
            WeaponController weaponController = other.GetComponentInChildren<WeaponController>();
            Apply(weaponController);
        }
    }

    protected abstract void Apply(WeaponController weaponController);
}
