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
    [FormerlySerializedAs("linkedKeypad")] public NumberPad linkedNumberPad;

    private int numberOfInteractor = 0;
    private Renderer rendererToChange;

    private void Start()
    {
        rendererToChange = GetComponent<MeshRenderer>();
    }

    public override bool IsHoverableBy(IXRHoverInteractor interactor)
    {
        return base.IsHoverableBy(interactor) && (interactor is UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor);
    }

    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);

        if (numberOfInteractor == 0)
        {
            rendererToChange.material = touchedMaterial;

            linkedNumberPad.ButttonPressed(buttonNumber);
        }

        numberOfInteractor += 1;
    }

    protected override void OnHoverExited(HoverExitEventArgs args)
    {
        base.OnHoverExited(args);

        numberOfInteractor -= 1;

        if (numberOfInteractor == 0)
        {
            rendererToChange.material = normalMaterial;
        }
    }
}
