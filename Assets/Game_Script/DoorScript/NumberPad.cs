using TMPro;
using UnityEngine;

public class NumberPad : MonoBehaviour
{
    public string sequence;
    public KeycardSpawner cardSpawner;
    public TextMeshProUGUI inputDisplayText;
    private string currentEnteredCode = string.Empty;

    private void Awake()
    {
        inputDisplayText.text = string.Empty;
    }

    public void ButttonPressed(int valuePressed)
    {
        currentEnteredCode += valuePressed;

        if (currentEnteredCode.Length == 1)
        {
            inputDisplayText.text = "*";
            inputDisplayText.color = Color.black;
        }
        else
        {
            inputDisplayText.text += "*";
        }

        if (currentEnteredCode.Length == sequence.Length)
        {
            if (currentEnteredCode == sequence)
            {
                Debug.Log("Right sequence entered");

                cardSpawner.SpawnKeyCard();

                inputDisplayText.text = "Code Valid!";
                inputDisplayText.color = Color.green;
            }

            else
            {
                Debug.Log("Wrong sequenced entered");
                inputDisplayText.text = "Invalid Code!";
                inputDisplayText.color = Color.red;
            }

            ResetSequence(false);
        }
    }

    public void ResetSequence(bool clearText)
    {
        currentEnteredCode = string.Empty;

        if (clearText)
        {
            inputDisplayText.text = string.Empty;
            inputDisplayText.color = Color.black;
        }
    }
}
