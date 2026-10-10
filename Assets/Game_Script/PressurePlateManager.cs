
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

    private HashSet<int> activePlates = new HashSet<int>();
    private bool puzzleCompleted = false;

    public void SetPlateState(int plateID, bool pressed)
    {
        if (pressed)
            activePlates.Add(plateID);
        else
            activePlates.Remove(plateID);

        Debug.Log("Plates: " + activePlates.Count
                  + "/" + pressurePlates.Length);

        if (!puzzleCompleted &&
            pressurePlates.Length > 0 &&
            activePlates.Count >= pressurePlates.Length)
        {
            OpenDoor();
        }
    }

    private void OpenDoor()
    {
        puzzleCompleted = true;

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