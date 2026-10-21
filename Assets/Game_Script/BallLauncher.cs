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
    public ParticleSystem[] muzzleFlashEffects = new ParticleSystem[5];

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
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }

        if (muzzleLight != null &&
            muzzleLight.enabled &&
            Time.time >= lightOffTime)
        {
            muzzleLight.enabled = false;
        }
    }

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
            Debug.LogError("Ball Prefab has no Rigidbody!");
        }

        // เล่นเสียงยิง
        if (audioSource != null && fireSound != null)
        {
            audioSource.PlayOneShot(fireSound, soundVolume);
        }

        // เล่น Particle Effects ทั้ง 5 อัน
        if (muzzleFlashEffects != null)
        {
            for (int i = 0; i < muzzleFlashEffects.Length; i++)
            {
                ParticleSystem effect = muzzleFlashEffects[i];

                if (effect == null)
                {
                    Debug.LogWarning(
                        "Effect ช่อง " + i + " ยังไม่ได้ใส่"
                    );
                    continue;
                }

                // เปิดใช้งาน Effect
                effect.gameObject.SetActive(true);

                // ย้ายไปยังตำแหน่งปากกระบอกปืน
                effect.transform.position = launchPoint.position;
                effect.transform.rotation = launchPoint.rotation;

                // ล้างอนุภาคเก่าและเล่นใหม่
                effect.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmittingAndClear
                );

                effect.Play(true);

                Debug.Log("ยิง Effect: " + effect.name);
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