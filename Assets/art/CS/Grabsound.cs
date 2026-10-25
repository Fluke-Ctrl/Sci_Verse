using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// ใส่สคริปต์นี้ไว้กับวัตถุที่มี XRGrabInteractable
/// จะเล่นเสียงเมื่อหยิบ (และปล่อย ถ้าใส่เสียงปล่อยไว้)
/// </summary>
[RequireComponent(typeof(XRGrabInteractable))]
public class GrabSound : MonoBehaviour
{
    [Header("Clips")]
    [SerializeField] private AudioClip grabClip;
    [SerializeField] private AudioClip releaseClip; // เว้นว่างได้ ถ้าไม่ต้องการเสียงปล่อย

    [Header("Settings")]
    [Range(0f, 1f)][SerializeField] private float volume = 1f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.95f, 1.05f); // สุ่ม pitch เล็กน้อย ไม่ให้ซ้ำซาก

    private XRGrabInteractable interactable;
    private AudioSource audioSource;

    private void Awake()
    {
        interactable = GetComponent<XRGrabInteractable>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f; // เสียง 3D ดังตามตำแหน่งของวัตถุ
    }

    private void OnEnable()
    {
        interactable.selectEntered.AddListener(OnGrab);
        interactable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnGrab);
        interactable.selectExited.RemoveListener(OnRelease);
    }

    private void OnGrab(SelectEnterEventArgs args) => Play(grabClip);

    private void OnRelease(SelectExitEventArgs args) => Play(releaseClip);

    private void Play(AudioClip clip)
    {
        if (clip == null) return;

        audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        audioSource.PlayOneShot(clip, volume);
    }
}