using UnityEngine;

public class Target : MonoBehaviour
{
    public bool isHit = false;
    public Material hitMaterial;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            if (!isHit)
            {
                isHit = true;

                Debug.Log("Target Hit!");

                GetComponent<Renderer>().material = hitMaterial;

            }
        }
    }
}