using System;
using Unity.Cinemachine;
using UnityEngine;

public class Rock : MonoBehaviour
{
    [SerializeField] ParticleSystem collisionParticleSystem;
    [SerializeField] AudioSource boulderSmashAduioSource;
    [SerializeField] float shakeModifer = 10f;
    [SerializeField] float collisionColdown = 1f;
    private float collisionTimer = -Mathf.Infinity;

    CinemachineImpulseSource cinemachineImpulseSource;
    void Awake()
    {
        cinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
    }

    void OnCollisionEnter(Collision other)
    {
        if (Time.time - collisionTimer >= collisionColdown)
        {
            FireImuplse();
            CollisionFX(other);
            collisionTimer = Time.time;
        }
        
    }

    void FireImuplse()
    {
        float distance = Vector3.Distance(transform.position, Camera.main.transform.position);
        float shakeIntensity = 1f / distance * shakeModifer;
        shakeIntensity = Math.Min(shakeIntensity, 1f);
        cinemachineImpulseSource.GenerateImpulse(shakeIntensity);
    }

    void CollisionFX(Collision other)
    {
        ContactPoint contactPoint = other.contacts[0];
        collisionParticleSystem.transform.position = contactPoint.point;
        collisionParticleSystem.Play();
        boulderSmashAduioSource.Play();
    }
}
