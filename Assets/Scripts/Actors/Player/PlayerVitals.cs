using Cinemachine;
using StarterAssets;
using UnityEngine;
using UnityEngine.UI;

public class PlayerVitals : MonoBehaviour
{
    [Range(1, 10)]
    [SerializeField] int startingHealth = 5;
    [SerializeField] CinemachineVirtualCamera deathVirtualCamera;
    [SerializeField] Transform weaponCamera;
    [SerializeField] Image[] shieldBars;
    [SerializeField] GameObject gameOverContainer;

    int healthPoints;
    int gameOverVirtualCameraPriority = 20;

    void Awake()
    {
        healthPoints = startingHealth;
        RefreshShieldDisplay();
    }

    public void ApplyDamage(int amount)
    {
        healthPoints -= amount;
        RefreshShieldDisplay();

        if (healthPoints <= 0)
        {
            HandleDeath();
        }
    }

    void HandleDeath()
    {
        weaponCamera.parent = null;
        deathVirtualCamera.Priority = gameOverVirtualCameraPriority;
        gameOverContainer.SetActive(true);
        StarterAssetsInputs inputSource = FindAnyObjectByType<StarterAssetsInputs>();
        inputSource.SetCursorState(false);
        Destroy(gameObject);
    }

    void RefreshShieldDisplay()
    {
        for (int index = 0; index < shieldBars.Length; index++)
        {
            shieldBars[index].gameObject.SetActive(index < healthPoints);
        }
    }
}
