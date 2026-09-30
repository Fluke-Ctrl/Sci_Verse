using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    [Header("Ball Settings")]
    public GameObject ballPrefab;
    public Transform firePoint;
    public float shootForce = 15f;
    public bool isHit = false;

    // ฟังก์ชันนี้จะถูกเรียกจาก XR Button
    public void Shoot()
    {
        // สร้างลูกบอลตรงตำแหน่ง FirePoint
        GameObject ball = Instantiate(
            ballPrefab,
            firePoint.position,
            firePoint.rotation
        );

        // ดึง Rigidbody ของลูกบอล
        Rigidbody rb = ball.GetComponent<Rigidbody>();

        // ยิงลูกบอลไปด้านหน้า
        rb.AddForce(
            firePoint.forward * shootForce,
            ForceMode.Impulse
        );

        if (!isHit)
        {
            isHit = true;

            Debug.Log("Ball Hit Target");

            Destroy(ball);

        }
        // ลบลูกบอลหลังจาก 5 วินาที
        Destroy(ball, 5f);
    }
}