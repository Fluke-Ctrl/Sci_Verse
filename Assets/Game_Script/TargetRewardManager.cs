
using System.Collections.Generic;
using UnityEngine;

public class TargetRewardManager : MonoBehaviour
{
    [Header("Target Settings")]
    public int requiredTargets = 3;

    [Header("Reward Settings")]
    public GameObject rewardPrefab;
    public Transform rewardSpawnPoint;

    [Header("Puzzle Passed Sound")]
    public AudioSource audioSource;
    public AudioClip puzzlePassedSound;
    [Range(0f, 1f)]
    public float soundVolume = 1f;

    private readonly HashSet<BallTarget> hitTargets =
        new HashSet<BallTarget>();

    private bool rewardSpawned = false;

    private void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public void TargetHit(BallTarget target)
    {
        if (target == null || rewardSpawned)
            return;

        // ป้องกันการนับเป้าเดิมซ้ำ
        if (!hitTargets.Add(target))
            return;

        Debug.Log(
            "Targets hit: " + hitTargets.Count
            + "/" + requiredTargets
        );

        if (hitTargets.Count >= requiredTargets)
        {
            SpawnReward();
        }
    }

    private void SpawnReward()
    {
        if (rewardSpawned)
            return;

        if (rewardPrefab == null ||
            rewardSpawnPoint == null)
        {
            Debug.LogWarning(
                "Please assign Reward Prefab and Spawn Point!"
            );
            return;
        }

        rewardSpawned = true;

        // เล่นเสียงเมื่อผ่าน Puzzle
        if (audioSource != null && puzzlePassedSound != null)
        {
            audioSource.PlayOneShot(
                puzzlePassedSound,
                soundVolume
            );
        }

        // สร้างรางวัล
        Instantiate(
            rewardPrefab,
            rewardSpawnPoint.position,
            rewardSpawnPoint.rotation
        );

        Debug.Log("All targets hit! Reward spawned.");
    }
}
