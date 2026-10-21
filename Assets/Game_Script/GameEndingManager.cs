
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndingManager : MonoBehaviour
{
    public GameObject missionCompletePanel;

    private bool isFinished = false;

    void Start()
    {
        missionCompletePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void CompleteMission()
    {
        if (isFinished) return;

        isFinished = true;
        missionCompletePanel.SetActive(true);
    }

    public void Retry()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
