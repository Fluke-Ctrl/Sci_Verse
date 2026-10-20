
using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    [Header("Ball Settings")]
    public GameObject ballPrefab;
    public Transform launchPoint;
    public float launchForce = 15f;

    [Header("Fire Settings")]
    public float fireCooldown = 0.3f;

    private float nextFireTime;

    private void Update()
    {
        // คลิกซ้ายเพื่อยิง
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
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

            Debug.Log("Ball Fired!");
        }
        else
        {
            Debug.LogError(
                "Ball Prefab has no Rigidbody!"
            );
        }
    }
}
