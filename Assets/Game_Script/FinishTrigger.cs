
using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    public GameEndingManager gameEndingManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player has reached the finish line!");
            gameEndingManager.CompleteMission();
        }
    }
}
