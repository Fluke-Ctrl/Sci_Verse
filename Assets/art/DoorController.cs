using UnityEngine;

public class DoorController : MonoBehaviour
{
    private Animator animator;
    void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }

    public void OpenDoor()
    {
        animator.SetTrigger("isOpen", true);
    }
    public void CloseDoor()
    {
        animator.SetTrigger("isOpen", false);
    }
}
