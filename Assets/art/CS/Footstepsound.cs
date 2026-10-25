using System;
using UnityEngine;

/// <summary>
/// เสียงเดินสำหรับ VR ใส่ไว้ที่ XR Origin
/// - เล่นก้าวแรกทันทีที่เริ่มเคลื่อนที่ จากนั้นเล่นต่อทุกครั้งที่ครบระยะก้าว
/// - เสียงก้าวเก่าจะค่อยๆ เฟดออกเมื่อก้าวใหม่เข้ามา ไม่ซ้อนกัน
/// - ไม่เล่นตอน teleport หรือตอนลอยอยู่กลางอากาศ
/// </summary>
public class FootstepSound : MonoBehaviour
{
    [Serializable]
    public class Surface
    {
        public string tag;            // Tag ของพื้นผิว เช่น "Metal", "Grass"
        public AudioClip[] clips;
    }

    [Header("References")]
    [SerializeField] private Transform head; // เว้นว่าง = ใช้ Main Camera

    [Header("Clips")]
    [SerializeField] private AudioClip[] defaultClips;
    [SerializeField] private Surface[] surfaces; // เสียงเฉพาะพื้นผิว (ไม่บังคับ)

    [Header("Step Settings")]
    [SerializeField] private float stepDistance = 0.7f;    // เดินไปกี่เมตรถึงจะเกิด 1 ก้าว
    [SerializeField] private float minSpeed = 0.3f;        // ความเร็วต่ำสุด (m/s) ที่ถือว่า "กำลังเดิน"
    [SerializeField] private float teleportThreshold = 1f; // ขยับเกินนี้ในเฟรมเดียว ถือว่า teleport
    [Range(0f, 1f)][SerializeField] private float volume = 0.8f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.9f, 1.1f);

    [Header("Overlap / Stop")]
    [SerializeField] private float fadeOutTime = 0.08f;    // เวลาเฟดเสียงเก่าออกเมื่อก้าวใหม่มา (วินาที)
    [SerializeField] private bool stopWhenIdle = true;     // หยุดเดินแล้วเฟดเสียงทิ้งเลย
    [SerializeField] private float idleDelay = 0.15f;      // หยุดนิ่งนานเท่านี้ถึงนับว่า "หยุดเดิน"

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayers = ~0;
    [SerializeField] private float groundCheckDistance = 3f; // ระยะยิง ray จากหัวลงพื้น

    private AudioSource[] sources = new AudioSource[2]; // สลับกัน 2 ตัว เพื่อให้เฟดเสียงเก่าได้
    private bool[] fading = new bool[2];
    private int current;

    private Vector3 lastPos;
    private float distanceAccum;
    private float smoothSpeed;
    private bool isMoving;
    private float idleTimer;
    private AudioClip lastClip;

    private void Awake()
    {
        if (head == null && Camera.main != null)
            head = Camera.main.transform;

        for (int i = 0; i < sources.Length; i++)
        {
            var go = new GameObject("FootstepAudio_" + i);
            go.transform.SetParent(transform, false);
            var src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 1f;
            sources[i] = src;
        }
    }

    private void Start()
    {
        if (head != null) lastPos = Flat(head.position);
    }

    private void Update()
    {
        UpdateFades();
        if (head == null) return;

        float dt = Mathf.Max(Time.deltaTime, 0.0001f);
        Vector3 pos = Flat(head.position);
        float moved = Vector3.Distance(pos, lastPos);
        lastPos = pos;

        // teleport: รีเซ็ตทุกอย่าง ไม่นับเป็นการเดิน
        if (moved > teleportThreshold)
        {
            distanceAccum = 0f;
            smoothSpeed = 0f;
            isMoving = false;
            idleTimer = 0f;
            return;
        }

        // ความเร็วแบบเรียบ กันค่ากระตุกจากการ track หัว
        float speed = moved / dt;
        smoothSpeed = Mathf.Lerp(smoothSpeed, speed, 1f - Mathf.Exp(-15f * dt));

        if (smoothSpeed >= minSpeed)
        {
            idleTimer = 0f;
            if (!isMoving)
            {
                isMoving = true;
                distanceAccum = stepDistance; // ทำให้เกิดก้าวแรกทันที
            }
        }
        else if (isMoving)
        {
            idleTimer += dt;
            if (idleTimer >= idleDelay)
            {
                isMoving = false;
                distanceAccum = 0f;
                if (stopWhenIdle) FadeOut(current);
            }
        }

        if (!isMoving) return;

        // อยู่กลางอากาศ = ไม่เล่น
        if (!GetGround(out RaycastHit hit)) return;

        distanceAccum += moved;
        if (distanceAccum >= stepDistance)
        {
            distanceAccum -= stepDistance;
            if (distanceAccum >= stepDistance) distanceAccum = 0f;
            PlayStep(hit);
        }
    }

    private bool GetGround(out RaycastHit hit)
    {
        return Physics.Raycast(head.position, Vector3.down, out hit,
            groundCheckDistance, groundLayers, QueryTriggerInteraction.Ignore);
    }

    private void PlayStep(RaycastHit hit)
    {
        AudioClip[] pool = defaultClips;

        if (surfaces != null)
        {
            foreach (var s in surfaces)
            {
                if (s.clips != null && s.clips.Length > 0 && hit.collider.CompareTag(s.tag))
                {
                    pool = s.clips;
                    break;
                }
            }
        }

        if (pool == null || pool.Length == 0) return;

        // สุ่มเสียง แต่ไม่ซ้ำกับครั้งก่อน
        AudioClip clip = pool[UnityEngine.Random.Range(0, pool.Length)];
        if (pool.Length > 1)
        {
            int tries = 0;
            while (clip == lastClip && tries++ < 5)
                clip = pool[UnityEngine.Random.Range(0, pool.Length)];
        }
        lastClip = clip;

        // เฟดเสียงก้าวเก่าออก แล้วสลับไปใช้ AudioSource อีกตัวเล่นก้าวใหม่
        FadeOut(current);
        current = 1 - current;

        AudioSource src = sources[current];
        src.Stop();
        fading[current] = false;
        src.transform.position = hit.point; // เสียงออกที่พื้นใต้เท้า
        src.pitch = UnityEngine.Random.Range(pitchRange.x, pitchRange.y);
        src.volume = volume;
        src.clip = clip;
        src.Play();
    }

    private void FadeOut(int index)
    {
        if (sources[index].isPlaying) fading[index] = true;
    }

    private void UpdateFades()
    {
        for (int i = 0; i < sources.Length; i++)
        {
            if (!fading[i]) continue;

            var src = sources[i];
            src.volume -= (volume / Mathf.Max(fadeOutTime, 0.01f)) * Time.deltaTime;
            if (src.volume <= 0f)
            {
                src.Stop();
                src.volume = volume;
                fading[i] = false;
            }
        }
    }

    private static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
}