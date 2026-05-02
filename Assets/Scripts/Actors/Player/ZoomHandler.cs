using Cinemachine;
using StarterAssets;
using UnityEngine;

public sealed class ZoomHandler
{
    readonly CinemachineVirtualCamera playerFollowCamera;
    readonly Camera weaponCamera;
    readonly GameObject zoomVignette;
    readonly FirstPersonController motionController;
    readonly float defaultFieldOfView;
    readonly float defaultRotationSpeed;

    public ZoomHandler(CinemachineVirtualCamera playerFollowCamera, Camera weaponCamera, GameObject zoomVignette, FirstPersonController motionController)
    {
        this.playerFollowCamera = playerFollowCamera;
        this.weaponCamera = weaponCamera;
        this.zoomVignette = zoomVignette;
        this.motionController = motionController;
        defaultFieldOfView = playerFollowCamera.m_Lens.FieldOfView;
        defaultRotationSpeed = motionController.RotationSpeed;
    }

    public void Apply(WeaponDefinition weaponDefinition, StarterAssetsInputs inputSource)
    {
        WeaponZoomConfig zoomConfig = weaponDefinition.Zoom;

        if (!zoomConfig.Enabled)
        {
            Reset();
            return;
        }

        if (inputSource.zoom)
        {
            playerFollowCamera.m_Lens.FieldOfView = zoomConfig.FieldOfView;
            weaponCamera.fieldOfView = zoomConfig.FieldOfView;
            zoomVignette.SetActive(true);
            motionController.ChangeRotationSpeed(zoomConfig.RotationSpeed);
        }
        else
        {
            Reset();
        }
    }

    void Reset()
    {
        playerFollowCamera.m_Lens.FieldOfView = defaultFieldOfView;
        weaponCamera.fieldOfView = defaultFieldOfView;
        zoomVignette.SetActive(false);
        motionController.ChangeRotationSpeed(defaultRotationSpeed);
    }
}
