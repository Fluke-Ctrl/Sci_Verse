
using TMPro;
using UnityEngine;

public class NumberPad : MonoBehaviour
{
    [Header("Code Settings")]
    public string sequence;
    public KeycardSpawner cardSpawner;
    public TextMeshProUGUI inputDisplayText;

    [Header("Sound Effects")]
    public AudioSource audioSource;
    public AudioClip correctCodeSound;
    public AudioClip wrongCodeSound;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    private string currentEnteredCode = string.Empty;

    private void Awake()
    {
        if (inputDisplayText != null)
        {
            inputDisplayText.text = string.Empty;
        }
    }

    public void ButttonPressed(int valuePressed)
    {
        currentEnteredCode += valuePressed;

        if (inputDisplayText != null)
        {
            if (currentEnteredCode.Length == 1)
            {
                inputDisplayText.text = "*";
                inputDisplayText.color = Color.black;
            }
            else
            {
                inputDisplayText.text += "*";
            }
        }

        if (currentEnteredCode.Length == sequence.Length)
        {
            if (currentEnteredCode == sequence)
            {
                Debug.Log("Right sequence entered");

                // Play correct code sound
                PlaySound(correctCodeSound);

                if (cardSpawner != null)
                {
                    cardSpawner.SpawnKeyCard();
                }

                if (inputDisplayText != null)
                {
                    inputDisplayText.text = "Code Valid!";
                    inputDisplayText.color = Color.green;
                }
            }
            else
            {
                Debug.Log("Wrong sequenced entered");

                // Play wrong code sound
                PlaySound(wrongCodeSound);

                if (inputDisplayText != null)
                {
                    inputDisplayText.text = "Invalid Code!";
                    inputDisplayText.color = Color.red;
                }
            }

            ResetSequence(false);
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip, soundVolume);
        }
    }

    public void ResetSequence(bool clearText)
    {
        currentEnteredCode = string.Empty;

        if (clearText && inputDisplayText != null)
        {
            inputDisplayText.text = string.Empty;
            inputDisplayText.color = Color.black;
        }
    }
}
