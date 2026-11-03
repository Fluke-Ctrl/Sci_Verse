using System.Collections;
using UnityEngine;

public class KeycardSpawner : MonoBehaviour
{
    [Header("Keycard Settings")]
    public GameObject keyCardPrefab;

    [Header("Spawn Delay")]
    public float spawnDelay = 3f;

    [Header("Spawn Sound")]
    public AudioSource audioSource;
    public AudioClip spawnSound;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    private bool isSpawning;

    public void SpawnKeyCard()
    {
        if (keyCardPrefab == null)
        {
            Debug.LogWarning("Keycard Prefab is missing!");
            return;
        }

        // กันไม่ให้เรียกซ้ำระหว่างรอ
        if (isSpawning)
            return;

        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        isSpawning = true;

        // รอให้เสียงตอนกดรหัสถูกเล่นจบก่อน
        yield return new WaitForSeconds(spawnDelay);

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