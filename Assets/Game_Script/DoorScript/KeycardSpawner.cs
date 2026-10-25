
using UnityEngine;

public class KeycardSpawner : MonoBehaviour
{
    [Header("Keycard Settings")]
    public GameObject keyCardPrefab;

    [Header("Spawn Sound")]
    public AudioSource audioSource;
    public AudioClip spawnSound;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    public void SpawnKeyCard()
    {
        if (keyCardPrefab == null)
        {
            Debug.LogWarning("Keycard Prefab is missing!");
            return;
        }

        // Spawn Keycard
        GameObject keycard = Instantiate(keyCardPrefab);
        keycard.transform.position = transform.position;

        // Play spawn sound
        if (audioSource != null && spawnSound != null)
        {
            audioSource.PlayOneShot(spawnSound, soundVolume);
        }

        Debug.Log("Keycard Spawned!");

        Destroy(gameObject);
    }
}
