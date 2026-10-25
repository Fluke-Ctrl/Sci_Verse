
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.Serialization;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class TouchButton : XRBaseInteractable
{
    [Header("Visuals")]
    public Material normalMaterial;
    public Material touchedMaterial;

    [Header("Button Data")]
    public int buttonNumber;

    [FormerlySerializedAs("linkedKeypad")]
    public NumberPad linkedNumberPad;

    [Header("Button Sound")]
    public AudioSource audioSource;
    public AudioClip buttonPressSound;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    private int numberOfInteractor = 0;
    private Renderer rendererToChange;

    private void Start()
    {
        rendererToChange = GetComponent<MeshRenderer>();
    }

    public override bool IsHoverableBy(
        IXRHoverInteractor interactor)
    {
        return base.IsHoverableBy(interactor)
            && interactor is XRDirectInteractor;
    }

    protected override void OnHoverEntered(
        HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);

        if (numberOfInteractor == 0)
        {
            if (rendererToChange != null &&
                touchedMaterial != null)
            {
                rendererToChange.material = touchedMaterial;
            }

            // Play button press sound
            if (audioSource != null &&
                buttonPressSound != null)
            {
                audioSource.PlayOneShot(
                    buttonPressSound,
                    soundVolume
                );
            }

            // Send button number to NumberPad
            if (linkedNumberPad != null)
            {
                linkedNumberPad.ButttonPressed(
                    buttonNumber
                );
            }
        }

        numberOfInteractor += 1;
    }

    protected override void OnHoverExited(
        HoverExitEventArgs args)
    {
        base.OnHoverExited(args);

        numberOfInteractor =
            Mathf.Max(0, numberOfInteractor - 1);

        if (numberOfInteractor == 0)
        {
            if (rendererToChange != null &&
                normalMaterial != null)
            {
                rendererToChange.material = normalMaterial;
            }
        }
    }
}
