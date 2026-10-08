using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class DoorHandle : XRBaseInteractable
{
    [Header("Door Handle Data")]
    public Transform draggedTransform;

    public Vector3 localDragDirection = new Vector3(-1, 0, 0);
    public float dragDistance = 0.8f;

    //arbitrary unit, not matching any "physic" reality, just a factor of how "heavy" the door is to pull
    public int doorWeight = 20;


    // ================== EXTENSION FOR THE VISUAL LINE ==========================
    [Header("Visual References")]
    public LineRenderer handleToHandLine;
    public LineRenderer dragVectorLine;
    //============================================================================

    private Vector3 startPosition;
    private Vector3 endPosition;

    private Vector3 worldDragDirection;

    private void Start()
    {
        worldDragDirection = transform.TransformDirection(localDragDirection).normalized;

        startPosition = draggedTransform.position;
        endPosition = startPosition + worldDragDirection * dragDistance;

        handleToHandLine.gameObject.SetActive(false);
        dragVectorLine.gameObject.SetActive(false);
    }

    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        if (updatePhase == XRInteractionUpdateOrder.UpdatePhase.Fixed && isSelected)
        {
            var interactorTransform = firstInteractorSelecting.GetAttachTransform(this);

            Vector3 selfToInteractor = interactorTransform.position - transform.position;

            float forceInDirectionOfDrag = Vector3.Dot(selfToInteractor, worldDragDirection);

            bool dragToEnd = forceInDirectionOfDrag > 0.0f;

            float absoluteForce = Mathf.Abs(forceInDirectionOfDrag);

            float speed = absoluteForce / Time.deltaTime / doorWeight;

            draggedTransform.position = Vector3.MoveTowards(draggedTransform.position,
                dragToEnd ? endPosition : startPosition,
                speed * Time.deltaTime);

            handleToHandLine.SetPosition(0, transform.position);
            handleToHandLine.SetPosition(1, interactorTransform.position);

            dragVectorLine.SetPosition(0, transform.position);
            dragVectorLine.SetPosition(1, transform.position + forceInDirectionOfDrag * worldDragDirection);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 worldDirection = transform.TransformDirection(localDragDirection);

        worldDirection.Normalize();

        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + worldDirection * dragDistance);
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        handleToHandLine.gameObject.SetActive(true);
        dragVectorLine.gameObject.SetActive(true);
    }
    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);

        handleToHandLine.gameObject.SetActive(false);
        dragVectorLine.gameObject.SetActive(false);
    }
}
