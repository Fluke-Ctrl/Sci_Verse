using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// ใส่สคริปต์นี้ไว้บน GameObject เดียวกับ CardReader
/// เล่นเสียงตอนรูดบัตร (ตอนการ์ดเริ่มเข้าเครื่องอ่าน)
/// </summary>
[RequireComponent(typeof(XRBaseInteractor))]
public class CardSwipeSound : MonoBehaviour
{
    [Header("Swipe Sound")]
    public AudioSource audioSource;   // เว้นว่างได้ สคริปต์จะสร้างให้เอง
    public AudioClip swipeSound;

    [Range(0f, 1f)]
    public float swipeVolume = 1f;

    [Header("Pitch")]
    public Vector2 pitchRange = new Vector2(0.95f, 1.05f);

    private XRBaseInteractor reader;

    private void Awake()
    {
        reader = GetComponent<XRBaseInteractor>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
        }
    }

    private void OnEnable()
    {
        reader.hoverEntered.AddListener(OnSwipeStart);
    }

    private void OnDisable()
    {
        reader.hoverEntered.RemoveListener(OnSwipeStart);
    }

    private void OnSwipeStart(HoverEnterEventArgs args)
    {
        if (audioSource == null || swipeSound == null)
            return;

        audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        audioSource.PlayOneShot(swipeSound, swipeVolume);
    }
}