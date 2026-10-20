using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class CardReader : XRSocketInteractor
{
    [Header("CardReader ReaderOptions Data")]
    public float allowedUprightErrorRange = 0.2f;

    [Header("Success References")]
    public GameObject visualLockToHide;
    public MonoBehaviour handleToEnable;

    private Vector3 hoverEntry;
    private bool swipIsValid;

    private Transform keycardTransform;

    public override bool CanSelect(IXRSelectInteractable interactable)
    {
        return false;
    }

    public override bool CanHover(IXRHoverInteractable interactable)
    {
        return interactable is Keycard;
    }

    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);

        keycardTransform = args.interactableObject.transform;
        hoverEntry = keycardTransform.position;
        swipIsValid = true;
    }

    protected override void OnHoverExited(HoverExitEventArgs args)
    {
        base.OnHoverExited(args);

        Vector3 entryToExit = keycardTransform.position - hoverEntry;

        if (swipIsValid && entryToExit.y < -0.15f)
        {
            visualLockToHide.gameObject.SetActive(false);
            handleToEnable.enabled = true;
        }

        keycardTransform = null;
    }

    private void Update()
    {
        if (keycardTransform != null)
        {
            Vector3 keycardUp = keycardTransform.forward;

            float dot = Vector3.Dot(keycardUp, Vector3.up);

            if (dot < 1 - allowedUprightErrorRange)
            {
                swipIsValid = false;
            }
        }
    }
}
