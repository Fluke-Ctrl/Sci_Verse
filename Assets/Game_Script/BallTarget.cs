
using UnityEngine;

public class BallTarget : MonoBehaviour
{
    [Header("Target Materials")]
    public Renderer targetRenderer;
    public Material redMaterial;
    public Material greenMaterial;

    [Header("Reward Manager")]
    public TargetRewardManager rewardManager;

    private bool hasBeenHit = false;

    private void Start()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();

        // เป้าที่ยังไม่โดนยิงเป็นสีแดง
        if (targetRenderer != null && redMaterial != null)
            targetRenderer.material = redMaterial;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasBeenHit)
            return;

        if (!collision.gameObject.CompareTag("BallProjectile"))
            return;

        hasBeenHit = true;

        // เปลี่ยนเป้าเป็นสีเขียวเมื่อถูกยิง
        if (targetRenderer != null && greenMaterial != null)
            targetRenderer.material = greenMaterial;

        // แจ้งระบบนับจำนวนเป้าที่ถูกยิง
        if (rewardManager != null)
            rewardManager.TargetHit(this);

        Debug.Log("Target hit: " + gameObject.name);

        // ไม่ปิด GameObject เพราะต้องการให้เห็นสีเขียว
    }
}
