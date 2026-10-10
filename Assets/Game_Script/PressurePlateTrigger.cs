
using UnityEngine;

public class PressurePlateTrigger : MonoBehaviour
{
    [Header("References")]
    public PressurePlateManager manager;

    [Tooltip("ID ของแป้นแต่ละอันต้องไม่ซ้ำกัน")]
    public int plateID = 0;

    public Renderer plateRenderer;

    [Header("Colors")]
    public Color normalColor = Color.gray;
    public Color pressedColor = Color.green;

    private bool isPressed;

    private void Start()
    {
        if (plateRenderer == null)
            plateRenderer = GetComponent<Renderer>();

        UpdateColor();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PuzzleBox"))
            SetPressed(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("PuzzleBox"))
            SetPressed(false);
    }

    private void SetPressed(bool value)
    {
        if (isPressed == value)
            return;

        isPressed = value;
        UpdateColor();

        if (manager != null)
            manager.SetPlateState(plateID, isPressed);
    }

    private void UpdateColor()
    {
        if (plateRenderer != null)
            plateRenderer.material.color =
                isPressed ? pressedColor : normalColor;
    }
}