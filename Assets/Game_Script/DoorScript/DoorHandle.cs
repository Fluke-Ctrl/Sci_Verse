
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class DoorHandle : XRBaseInteractable
{
    [Header("Door Handle Data")]
    public Transform draggedTransform;
    public Vector3 localDragDirection = new Vector3(-1, 0, 0);
    public float dragDistance = 0.8f;
    public int doorWeight = 20;

    [Header("Visual References")]
    public LineRenderer handleToHandLine;
    public LineRenderer dragVectorLine;

    [Header("Door Drag Sound")]
    public AudioSource audioSource;
    public AudioClip dragSound;

    private Vector3 startPosition;
    private Vector3 endPosition;
    private Vector3 worldDragDirection;

    private void Start()
    {
        worldDragDirection =
            transform.TransformDirection(localDragDirection).normalized;

        startPosition = draggedTransform.position;
        endPosition = startPosition + worldDragDirection * dragDistance;

        handleToHandLine.gameObject.SetActive(false);
        dragVectorLine.gameObject.SetActive(false);

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.clip = dragSound;
            audioSource.loop = true;
            audioSource.playOnAwake = false;
            audioSource.Stop();
        }
    }

    public override void ProcessInteractable(
        XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        if (updatePhase == XRInteractionUpdateOrder.UpdatePhase.Fixed
            && isSelected)
        {
            var interactorTransform =
                firstInteractorSelecting.GetAttachTransform(this);

            Vector3 selfToInteractor =
                interactorTransform.position - transform.position;

            float forceInDirectionOfDrag =
                Vector3.Dot(selfToInteractor, worldDragDirection);

            bool dragToEnd = forceInDirectionOfDrag > 0.0f;
            float absoluteForce = Mathf.Abs(forceInDirectionOfDrag);

            float speed = absoluteForce / Time.deltaTime / doorWeight;

            Vector3 previousPosition = draggedTransform.position;

            draggedTransform.position = Vector3.MoveTowards(
                draggedTransform.position,
                dragToEnd ? endPosition : startPosition,
                speed * Time.deltaTime
            );

            // เล่นเสียงเฉพาะตอนประตูมีการเคลื่อนที่
            bool isDragging =
                Vector3.Distance(previousPosition, draggedTransform.position)
                > 0.0001f;

            if (audioSource != null && dragSound != null)
            {
                if (isDragging && !audioSource.isPlaying)
                    audioSource.Play();
                else if (!isDragging && audioSource.isPlaying)
                    audioSource.Pause();
            }

            handleToHandLine.SetPosition(0, transform.position);
            handleToHandLine.SetPosition(1, interactorTransform.position);

            dragVectorLine.SetPosition(0, transform.position);
            dragVectorLine.SetPosition(
                1,
                transform.position
                    + forceInDirectionOfDrag * worldDragDirection
            );
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 worldDirection =
            transform.TransformDirection(localDragDirection).normalized;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(
            transform.position,
            transform.position + worldDirection * dragDistance
        );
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

        // หยุดเสียงเมื่อปล่อยมือ
        if (audioSource != null)
            audioSource.Stop();
    }

    private void OnDisable()
    {
        if (audioSource != null)
            audioSource.Stop();
    }
}
