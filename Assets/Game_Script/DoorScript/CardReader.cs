using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class CardReader : XRSocketInteractor
{
    [Header("CardReader ReaderOptions Data")]
    public float allowedUprightErrorRange = 0.2f;

    [Header("Success References")]
    public GameObject visualLockToHide;
    public MonoBehaviour handleToEnable;

    [Header("Door Sound")]
    public AudioSource audioSource;
    public AudioClip doorSound;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    [Header("Card Fall Delay")]
    public float fallDelay = 3f;

    private Vector3 hoverEntry;
    private bool swipIsValid;

    private Transform keycardTransform;

    public override bool CanSelect(IXRSelectInteractable interactable)
    {
        return false;
    }

    public override bool CanHover(IXRHoverInteractable interactable)
    {
        return interactable is Keycard;
    }

    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);

        keycardTransform = args.interactableObject.transform;
        hoverEntry = keycardTransform.position;
        swipIsValid = true;
    }

    protected override void OnHoverExited(HoverExitEventArgs args)
    {
        base.OnHoverExited(args);

        if (keycardTransform == null)
            return;

        Vector3 entryToExit =
            keycardTransform.position - hoverEntry;

        if (swipIsValid && entryToExit.y < -0.15f)
        {
            if (visualLockToHide != null)
                visualLockToHide.SetActive(false);

            if (handleToEnable != null)
                handleToEnable.enabled = true;

            // Play door sound
            if (audioSource != null && doorSound != null)
            {
                audioSource.PlayOneShot(
                    doorSound,
                    soundVolume
                );
            }

            // หน่วงการ์ดไว้ก่อนตก
            if (keycardTransform.TryGetComponent(out Rigidbody rb))
            {
                StartCoroutine(HoldCardRoutine(rb, args.interactableObject));
            }

            Debug.Log("Keycard accepted! Door unlocked.");
        }

        keycardTransform = null;
    }

    private IEnumerator HoldCardRoutine(Rigidbody rb, IXRHoverInteractable interactable)
    {
        // ถ้าผู้เล่นยังถือการ์ดอยู่ ให้ XRI จัดการเอง ไม่ต้องหน่วง
        var selectable = interactable as IXRSelectInteractable;
        if (selectable != null && selectable.isSelected)
            yield break;

        bool wasKinematic = rb.isKinematic;

        rb.linearVelocity = Vector3.zero;       // ถ้าใช้ Unity เวอร์ชันเก่า (ก่อน Unity 6) ใช้ rb.velocity
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;                  // ลอยค้าง

        yield return new WaitForSeconds(fallDelay);

        if (rb != null)
        {
            // ถ้าระหว่างรอผู้เล่นหยิบการ์ดไปแล้ว ปล่อยให้ XRI จัดการ
            if (selectable == null || !selectable.isSelected)
                rb.isKinematic = wasKinematic;  // คืนค่าเดิม แล้วการ์ดจะตก
        }
    }

    private void Update()
    {
        if (keycardTransform != null)
        {
            Vector3 keycardUp = keycardTransform.forward;

            float dot = Vector3.Dot(keycardUp, Vector3.up);

            if (dot < 1 - allowedUprightErrorRange)
            {
                swipIsValid = false;
            }
        }
    }
}