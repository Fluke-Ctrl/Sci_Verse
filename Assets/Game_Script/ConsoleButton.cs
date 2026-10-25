
using UnityEngine;

public class ConsoleButton : MonoBehaviour
{
    public enum ButtonType
    {
        ChangeSymbol,
        Submit
    }

    [Header("Button Settings")]
    public ButtonType buttonType;

    [Header("Button Sound")]
    public AudioSource audioSource;
    public AudioClip pressSound;

    [Header("Target Slot")]
    public SymbolSlot targetSlot;

    [Header("Puzzle Manager")]
    public PuzzleManager puzzleManager;

    public void PressButton()
    {
        // Play button sound
        if (audioSource != null && pressSound != null)
        {
            audioSource.PlayOneShot(pressSound);
        }

        if (buttonType == ButtonType.Submit)
        {
            if (puzzleManager != null)
            {
                puzzleManager.SubmitAnswer();
            }
            else
            {
                Debug.LogWarning("Puzzle Manager is missing!");
            }

            return;
        }

        if (targetSlot == null)
        {
            Debug.LogWarning("Target Slot is missing!");
            return;
        }

        targetSlot.NextSymbol();
    }
}
