using Unity.Cinemachine;
using UnityEngine;

public class Rock : MonoBehaviour
{
   
    [SerializeField] float ShakeIntensity = 10f;
    [SerializeField] ParticleSystem CollisionParticleSystem;
    [SerializeField] AudioSource BoulderSmashAudioSource;
    [SerializeField] float collisionCooldown = 1f; // Cooldown time in seconds

    CinemachineImpulseSource cinemachineImpulseSource;

    float CollisionTimer = 1f;  

    private void Awake()
    {
        cinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
    }
    
    void Update()
    {
       CollisionTimer += Time.deltaTime;
    }

    void OnCollisionEnter(Collision other)
    {
        if (CollisionTimer < collisionCooldown)return;
        Impluse();
        CollisionFX(other);
        CollisionTimer = 0f; // Reset the timer after a collision

    }


    void Impluse()
    {
        float distance = Vector3.Distance(transform.position, Camera.main.transform.position);
        float shakeIntensity = 1f / distance;
        shakeIntensity = Mathf.Min(shakeIntensity, 1f);
        cinemachineImpulseSource.GenerateImpulse(shakeIntensity);
    }

    void CollisionFX(Collision other)
    {
        
            ContactPoint contact = other.contacts[0];
            CollisionParticleSystem.transform.position = contact.point;
            CollisionParticleSystem.Play();
            BoulderSmashAudioSource.Play();
        
    }
}
