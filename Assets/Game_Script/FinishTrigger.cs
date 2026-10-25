
using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    [Header("Game Ending")]
    public GameEndingManager gameEndingManager;

    [Header("Finish Sound")]
    public AudioSource audioSource;
    public AudioClip finishSound;

    private bool hasFinished = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (hasFinished)
            return;

        hasFinished = true;

        Debug.Log("Player has reached the finish line!");

        // Play finish sound
        if (audioSource != null && finishSound != null)
        {
            audioSource.PlayOneShot(finishSound);
        }

        if (gameEndingManager != null)
        {
            gameEndingManager.CompleteMission();
        }
        else
        {
            Debug.LogWarning("Game Ending Manager is missing!");
        }
    }
}
