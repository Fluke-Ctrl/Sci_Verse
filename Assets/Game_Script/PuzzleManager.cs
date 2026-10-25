
using UnityEngine;
using TMPro;

public class PuzzleManager : MonoBehaviour
{
    [Header("Puzzle Slots")]
    public SymbolSlot[] slots;

    [Header("Exit")]
    public Animator doorAnimator;
    public GameObject doorCollider;
    public TMP_Text resultText;

    [Header("Puzzle Complete Sound")]
    public AudioSource audioSource;
    public AudioClip puzzleCompleteSound;

    [Header("Reward Prefab")]
    public GameObject rewardPrefab;
    public Transform spawnPoint;

    private bool puzzleSolved = false;

    private readonly SymbolSlot.Symbol[] correctOrder =
    {
        SymbolSlot.Symbol.Circle,
        SymbolSlot.Symbol.Triangle,
        SymbolSlot.Symbol.Square,
        SymbolSlot.Symbol.Star
    };

    public void SubmitAnswer()
    {
        if (puzzleSolved)
            return;

        if (slots == null || slots.Length != 4)
        {
            Debug.LogWarning("Please assign exactly 4 Symbol Slots!");
            return;
        }

        for (int i = 0; i < correctOrder.Length; i++)
        {
            if (slots[i] == null ||
                slots[i].currentSymbol != correctOrder[i])
            {
                if (resultText != null)
                    resultText.text = "Incorrect! Try Again.";

                Debug.Log("Wrong answer!");
                return;
            }
        }

        SolvePuzzle();
    }

    private void SolvePuzzle()
    {
        puzzleSolved = true;

        // Play puzzle complete sound
        if (audioSource != null && puzzleCompleteSound != null)
        {
            audioSource.PlayOneShot(puzzleCompleteSound);
        }

        if (resultText != null)
            resultText.text = "ESCAPE COMPLETE!";

        if (doorAnimator != null)
            doorAnimator.SetTrigger("Open");

        if (doorCollider != null)
            doorCollider.SetActive(false);

        // Spawn Reward
        if (rewardPrefab != null && spawnPoint != null)
        {
            Instantiate(
                rewardPrefab,
                spawnPoint.position,
                spawnPoint.rotation
            );

            Debug.Log("Reward Spawned!");
        }
        else
        {
            Debug.LogWarning(
                "Please assign Reward Prefab and Spawn Point!"
            );
        }

        Debug.Log("Final Puzzle Solved!");
    }
}
