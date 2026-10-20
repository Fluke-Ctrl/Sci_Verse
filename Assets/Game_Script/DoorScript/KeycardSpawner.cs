using UnityEngine;

public class KeycardSpawner : MonoBehaviour
{
    public GameObject keyCardPrefab;

    public void SpawnKeyCard()
    {
        GameObject keycard = Instantiate(keyCardPrefab);
        keycard.transform.position = transform.position;

        Destroy(gameObject);
    }
}
