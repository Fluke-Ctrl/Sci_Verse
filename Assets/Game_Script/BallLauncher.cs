
using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    [Header("Ball Settings")]
    public GameObject ballPrefab;
    public Transform launchPoint;
    public float launchForce = 15f;

    [Header("Fire Settings")]
    public float fireCooldown = 0.3f;

    [Header("Sound Effect")]
    public AudioSource audioSource;
    public AudioClip fireSound;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    [Header("Muzzle Flash Effects")]
    public ParticleSystem[] muzzleFlashEffects =
        new ParticleSystem[5];

    [Header("Muzzle Light Effect")]
    public Light muzzleLight;
    public float lightDuration = 0.05f;

    private float nextFireTime;
    private float lightOffTime;

    private void Start()
    {
        if (muzzleLight != null)
            muzzleLight.enabled = false;
    }

    private void Update()
    {
        // ปิดแสงวาบเมื่อครบเวลา
        if (muzzleLight != null &&
            muzzleLight.enabled &&
            Time.time >= lightOffTime)
        {
            muzzleLight.enabled = false;
        }
    }

    // เรียกผ่าน XR Grab Interactable Event
    public void Shoot()
    {
        if (Time.time < nextFireTime)
            return;

        if (ballPrefab == null || launchPoint == null)
        {
            Debug.LogWarning(
                "Please assign Ball Prefab and Launch Point!"
            );
            return;
        }

        nextFireTime = Time.time + fireCooldown;

        // สร้างกระสุน
        GameObject ball = Instantiate(
            ballPrefab,
            launchPoint.position,
            launchPoint.rotation
        );

        Rigidbody rb = ball.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.AddForce(
                launchPoint.forward * launchForce,
                ForceMode.Impulse
            );
        }
        else
        {
            Debug.LogError(
                "Ball Prefab has no Rigidbody!"
            );
        }

        // เล่นเสียง
        if (audioSource != null && fireSound != null)
        {
            audioSource.PlayOneShot(
                fireSound,
                soundVolume
            );
        }

        // เล่น Particle Effects
        if (muzzleFlashEffects != null)
        {
            foreach (ParticleSystem effect
                     in muzzleFlashEffects)
            {
                if (effect == null)
                    continue;

                effect.gameObject.SetActive(true);

                effect.transform.position =
                    launchPoint.position;

                effect.transform.rotation =
                    launchPoint.rotation;

                effect.Stop(
                    true,
                    ParticleSystemStopBehavior
                        .StopEmittingAndClear
                );

                effect.Play(true);
            }
        }

        // เปิดแสงวาบ
        if (muzzleLight != null)
        {
            muzzleLight.enabled = true;
            lightOffTime = Time.time + lightDuration;
        }

        Debug.Log("Ball Fired!");
    }
}
