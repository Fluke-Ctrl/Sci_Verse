using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class FasterWalk : MonoBehaviour
{
    [Header("Speed")]
    public float walkSpeed = 3f;      // ความเร็วเดินปกติ (ค่าเดิมของ Unity คือ 1)
    public float sprintSpeed = 6f;    // ความเร็วตอนวิ่ง

    [Header("Sprint (ไม่บังคับ)")]
    public InputActionReference sprintAction; // เช่น กดปุ่ม Thumbstick Click ค้าง

    ContinuousMoveProviderBase moveProvider;

    void Awake()
    {
        moveProvider = GetComponentInChildren<ContinuousMoveProviderBase>();
        if (moveProvider == null)
            moveProvider = FindObjectOfType<ContinuousMoveProviderBase>();

        if (moveProvider == null)
            Debug.LogWarning("ไม่พบ Continuous Move Provider ในซีน", this);
    }

    void OnEnable()
    {
        if (sprintAction != null) sprintAction.action.Enable();
    }

    void Update()
    {
        if (moveProvider == null) return;

        bool sprinting = sprintAction != null && sprintAction.action.IsPressed();
        moveProvider.moveSpeed = sprinting ? sprintSpeed : walkSpeed;
    }
}