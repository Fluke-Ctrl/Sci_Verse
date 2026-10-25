
using System.Collections.Generic;
using UnityEngine;

public class PressurePlateManager : MonoBehaviour
{
    [Header("Puzzle Settings")]
    public GameObject exitDoor;
    public GameObject[] pressurePlates;

    [Header("Reward")]
    public GameObject codePaperPrefab;
    public Transform paperSpawnPoint;

    [Header("Puzzle Complete Sound")]
    public AudioSource audioSource;
    public AudioClip puzzleCompleteSound;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    private HashSet<int> activePlates = new HashSet<int>();
    private bool puzzleCompleted = false;

    private void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public void SetPlateState(int plateID, bool pressed)
    {
        if (puzzleCompleted)
            return;

        if (pressed)
            activePlates.Add(plateID);
        else
            activePlates.Remove(plateID);

        Debug.Log("Plates: " + activePlates.Count
                  + "/" + pressurePlates.Length);

        if (pressurePlates.Length > 0 &&
            activePlates.Count >= pressurePlates.Length)
        {
            OpenDoor();
        }
    }

    private void OpenDoor()
    {
        if (puzzleCompleted)
            return;

        puzzleCompleted = true;

        // เล่นเสียงเมื่อทำ Puzzle สำเร็จ
        if (audioSource != null && puzzleCompleteSound != null)
        {
            audioSource.PlayOneShot(
                puzzleCompleteSound,
                soundVolume
            );
        }

        // เปิดประตู
        if (exitDoor != null)
            exitDoor.SetActive(false);

        // สร้างกระดาษรหัส
        if (codePaperPrefab != null && paperSpawnPoint != null)
        {
            Instantiate(
                codePaperPrefab,
                paperSpawnPoint.position,
                paperSpawnPoint.rotation
            );

            Debug.Log("Puzzle Complete! Code paper spawned!");
        }
        else
        {
            Debug.LogWarning(
                "Please assign Code Paper Prefab and Paper Spawn Point!"
            );
        }
    }
}
