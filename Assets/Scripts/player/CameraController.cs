using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] ParticleSystem SpeedupParticleSystem;
    [SerializeField] float minFOV = 35f;
    [SerializeField] float maxFOV = 85f;
    [SerializeField] float zoomDuration = 1f;
    [SerializeField] float zoomSpeedModifier = 5f;
    CinemachineCamera cinemachineCamera;

    private void Awake()
    {
        cinemachineCamera = GetComponent<CinemachineCamera>();
    }

    public void ChangeFOV(float speedAmount)
    {
        StopAllCoroutines();
        StartCoroutine(ChangeFOVCoroutine(speedAmount));
        {
            if (speedAmount > 0)
            {
                SpeedupParticleSystem.Play();
            }
            
        }
    }
    IEnumerator ChangeFOVCoroutine(float speedAmount)
    {
        float startFOV = cinemachineCamera.Lens.FieldOfView;
        float targetFOV = Mathf.Clamp(startFOV + speedAmount * zoomSpeedModifier, minFOV, maxFOV);

        float elapsedTime = 0f;
        while (elapsedTime < zoomDuration) 
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / zoomDuration;
            cinemachineCamera.Lens.FieldOfView = Mathf.Lerp(startFOV, targetFOV, t);
            yield return null;
        }
        
        cinemachineCamera.Lens.FieldOfView = targetFOV;

    }

        
    }