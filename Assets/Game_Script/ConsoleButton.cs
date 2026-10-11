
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

    [Header("Target Slot")]
    public SymbolSlot targetSlot;

    [Header("Puzzle Manager")]
    public PuzzleManager puzzleManager;

    public void PressButton()
    {
        if (buttonType == ButtonType.Submit)
        {
            if (puzzleManager != null)
            {
                puzzleManager.SubmitAnswer();
            }
            else
            {
                Debug.LogWarning(
                    "Puzzle Manager is missing!"
                );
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