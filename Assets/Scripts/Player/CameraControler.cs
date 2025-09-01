using System.Collections;
using Unity.Cinemachine;
using UnityEditor.EditorTools;
using UnityEngine;

public class CameraControler : MonoBehaviour
{
    [Header("Speed effect")]
    [SerializeField] ParticleSystem speedupParticleSystem;
    [Header("Camera FOV settings")]
    [SerializeField] float minFOV = 35f;
    [SerializeField] float maxFOV = 85f;
    [Tooltip("How long camera will be in diffrent zoom")]
    [SerializeField] float zoomDuration = 1f;
    [Tooltip("Chenging speed of zooming camera")]
    [SerializeField] float zoomSpeedModifer = 5f;
    [Header("Our main cemara")]
    CinemachineCamera cinemachineCamera;

    void Awake()
    {
        cinemachineCamera = GetComponent<CinemachineCamera>();
    }
    public void ChangeCameraFOV(float speedAmount)
    {
        StopAllCoroutines();
        StartCoroutine(ChangeFOVRoutine(speedAmount));

        if (speedAmount > 0)
        {
            speedupParticleSystem.Play();
        }
    }

    IEnumerator ChangeFOVRoutine(float speedAmount)
    {
        float startFOV = cinemachineCamera.Lens.FieldOfView;
        float targetFOV = Mathf.Clamp(startFOV + speedAmount * zoomSpeedModifer, minFOV, maxFOV);

        float elapsedTime = 0f;

        while (elapsedTime < zoomDuration)
        {
            float t = elapsedTime / zoomDuration;
            elapsedTime += Time.deltaTime;

            cinemachineCamera.Lens.FieldOfView = Mathf.Lerp(startFOV, targetFOV, t);
            yield return null;
        }

        cinemachineCamera.Lens.FieldOfView = targetFOV;

    }
}
