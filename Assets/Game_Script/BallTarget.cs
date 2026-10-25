
using UnityEngine;

public class BallTarget : MonoBehaviour
{
    [Header("Target Materials")]
    public Renderer targetRenderer;
    public Material redMaterial;
    public Material greenMaterial;

    [Header("Reward Manager")]
    public TargetRewardManager rewardManager;

    [Header("Hit Sound")]
    public AudioSource audioSource;
    public AudioClip hitSound;
    [Range(0f, 1f)]
    public float hitVolume = 1f;

    private bool hasBeenHit = false;

    private void Start()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();

        if (targetRenderer != null && redMaterial != null)
            targetRenderer.material = redMaterial;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasBeenHit)
            return;

        if (!collision.gameObject.CompareTag("BallProjectile"))
            return;

        hasBeenHit = true;

        // เปลี่ยนสีเป้าเป็นสีเขียว
        if (targetRenderer != null && greenMaterial != null)
            targetRenderer.material = greenMaterial;

        // เล่นเสียงเมื่อกระสุนโดนเป้า
        if (audioSource != null && hitSound != null)
            audioSource.PlayOneShot(hitSound, hitVolume);

        // แจ้งระบบนับจำนวนเป้าที่ถูกยิง
        if (rewardManager != null)
            rewardManager.TargetHit(this);

        Debug.Log("Target hit: " + gameObject.name);
    }
}
