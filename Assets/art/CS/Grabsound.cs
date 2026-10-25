using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// ใส่สคริปต์นี้ไว้กับวัตถุที่มี XRGrabInteractable (และ Rigidbody + Collider)
/// - เล่นเสียงตอนหยิบ / ปล่อย
/// - เล่นเสียงตอนของตกหรือชนพื้น/วัตถุอื่น (ดังตามแรงกระแทก)
/// มีการโหลดเสียงล่วงหน้าและข้ามช่วงเงียบต้นคลิป เพื่อลดอาการเสียงช้ากว่าภาพ
/// </summary>
[RequireComponent(typeof(XRGrabInteractable))]
public class GrabSound : MonoBehaviour
{
    [Header("Grab / Release Clips")]
    [SerializeField] private AudioClip grabClip;
    [SerializeField] private AudioClip releaseClip; // เว้นว่างได้ ถ้าไม่ต้องการเสียงปล่อย

    [Header("Impact (ตอนของตก/ชน)")]
    [SerializeField] private AudioClip[] impactClips;                   // ใส่หลายไฟล์ จะสุ่มเล่น
    [SerializeField] private float minImpactSpeed = 0.8f;               // ชนเบากว่านี้ (m/s) ไม่มีเสียง
    [SerializeField] private float maxImpactSpeed = 6f;                 // ชนแรงเท่านี้ขึ้นไป = ดังสุด
    [Range(0f, 1f)][SerializeField] private float minImpactVolume = 0.2f; // ความดังตอนชนเบาสุด
    [SerializeField] private float impactCooldown = 0.1f;               // กันเสียงรัวตอนของเด้ง/กลิ้ง
    [SerializeField] private float ignoreAfterRelease = 0.15f;          // เพิ่งปล่อยมือ ไม่นับการชน (กันชนกับมือตัวเอง)

    [Header("Settings")]
    [Range(0f, 1f)][SerializeField] private float volume = 1f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.95f, 1.05f); // สุ่ม pitch เล็กน้อย ไม่ให้ซ้ำซาก
    [SerializeField] private float startOffset = 0f; // ข้ามช่วงเงียบต้นคลิป (วินาที) ใช้กับเสียงหยิบ/ปล่อย

    private XRGrabInteractable interactable;
    private AudioSource audioSource;   // เสียงหยิบ/ปล่อย
    private AudioSource impactSource;  // เสียงชน (แยกกัน เสียงจะได้ไม่ตัดกัน)

    private bool isHeld;
    private float lastReleaseTime = -999f;
    private float lastImpactTime = -999f;
    private float enableTime;
    private AudioClip lastImpactClip;

    private void Awake()
    {
        interactable = GetComponent<XRGrabInteractable>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f; // เสียง 3D ดังตามตำแหน่งของวัตถุ

        // สร้าง object ลูกไว้ใส่ AudioSource ของเสียงชน เพื่อให้ย้ายตำแหน่งเสียงไปที่จุดชนได้ โดยไม่ขยับตัววัตถุ
        var impactGo = new GameObject("ImpactAudio");
        impactGo.transform.SetParent(transform, false);
        impactSource = impactGo.AddComponent<AudioSource>();
        impactSource.playOnAwake = false;
        impactSource.spatialBlend = 1f;

        // โหลดเสียงเตรียมไว้ล่วงหน้า จะได้ไม่หน่วงตอนเล่นครั้งแรก
        if (grabClip != null) grabClip.LoadAudioData();
        if (releaseClip != null) releaseClip.LoadAudioData();
        if (impactClips != null)
            foreach (var c in impactClips)
                if (c != null) c.LoadAudioData();
    }

    private void OnEnable()
    {
        enableTime = Time.time;
        interactable.selectEntered.AddListener(OnGrab);
        interactable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnGrab);
        interactable.selectExited.RemoveListener(OnRelease);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        isHeld = true;
        Play(grabClip);
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        isHeld = false;
        lastReleaseTime = Time.time;
        Play(releaseClip);
    }

    private void Play(AudioClip clip)
    {
        if (clip == null) return;

        audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        audioSource.volume = volume;
        audioSource.clip = clip;
        audioSource.time = Mathf.Min(startOffset, clip.length - 0.01f);
        audioSource.Play();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (impactClips == null || impactClips.Length == 0) return;

        // ถือค้างอยู่ หรือเพิ่งปล่อยมือ ไม่นับ
        if (isHeld) return;
        if (Time.time - lastReleaseTime < ignoreAfterRelease) return;

        // เพิ่งเกิดในฉาก ยังไม่นับ (กันเสียงตอนของวางอยู่แล้วตอนเริ่มเกม)
        if (Time.time - enableTime < 0.3f) return;

        // กันเสียงรัว
        if (Time.time - lastImpactTime < impactCooldown) return;

        float speed = collision.relativeVelocity.magnitude;
        if (speed < minImpactSpeed) return;

        lastImpactTime = Time.time;

        // ยิ่งชนแรง ยิ่งดัง
        float t = Mathf.InverseLerp(minImpactSpeed, maxImpactSpeed, speed);
        float impactVolume = Mathf.Lerp(minImpactVolume, 1f, t) * volume;

        // สุ่มเสียง แต่ไม่ซ้ำกับครั้งก่อน
        AudioClip clip = impactClips[Random.Range(0, impactClips.Length)];
        if (impactClips.Length > 1)
        {
            int tries = 0;
            while (clip == lastImpactClip && tries++ < 5)
                clip = impactClips[Random.Range(0, impactClips.Length)];
        }
        lastImpactClip = clip;
        if (clip == null) return;

        // เสียงออกที่จุดที่ชน
        if (collision.contactCount > 0)
            impactSource.transform.position = collision.GetContact(0).point;

        impactSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        impactSource.PlayOneShot(clip, impactVolume);
    }
}