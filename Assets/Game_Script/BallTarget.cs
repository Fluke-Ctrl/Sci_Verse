
using UnityEngine;

public class BallTarget : MonoBehaviour
{
    [Header("Target Settings")]
    public TargetRewardManager rewardManager;

    private bool alreadyHit = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (alreadyHit)
            return;

        if (!collision.gameObject.CompareTag("BallProjectile"))
            return;

        alreadyHit = true;

        if (rewardManager != null)
        {
            rewardManager.TargetHit(this);
        }

        // ปิดเป้าหมายเมื่อถูกยิงสำเร็จ
        gameObject.SetActive(false);
    }
}
