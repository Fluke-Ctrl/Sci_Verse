
using UnityEngine;

public class SymbolSlot : MonoBehaviour
{
    public enum Symbol
    {
        Circle,
        Triangle,
        Square,
        Star
    }

    [Header("Symbol Prefabs")]
    public GameObject circlePrefab;
    public GameObject trianglePrefab;
    public GameObject squarePrefab;
    public GameObject starPrefab;

    [Header("Spawn Point")]
    public Transform symbolSpawnPoint;

    [Header("Current Symbol")]
    public Symbol currentSymbol = Symbol.Circle;

    private GameObject currentSymbolObject;

    private void Start()
    {
        UpdateSymbol();
    }

    public void NextSymbol()
    {
        currentSymbol = (Symbol)(
            ((int)currentSymbol + 1) % 4
        );

        UpdateSymbol();
    }

    private void UpdateSymbol()
    {
        // ลบสัญลักษณ์เดิม
        if (currentSymbolObject != null)
        {
            Destroy(currentSymbolObject);
        }

        if (symbolSpawnPoint == null)
        {
            Debug.LogWarning(
                "Symbol Spawn Point is missing!"
            );
            return;
        }

        // เลือก Prefab ตาม Symbol ปัจจุบัน
        GameObject prefabToSpawn = null;

        switch (currentSymbol)
        {
            case Symbol.Circle:
                prefabToSpawn = circlePrefab;
                break;

            case Symbol.Triangle:
                prefabToSpawn = trianglePrefab;
                break;

            case Symbol.Square:
                prefabToSpawn = squarePrefab;
                break;

            case Symbol.Star:
                prefabToSpawn = starPrefab;
                break;
        }

        if (prefabToSpawn == null)
        {
            Debug.LogWarning(
                "Symbol Prefab is missing!"
            );
            return;
        }

        // สร้างสัญลักษณ์ ณ จุดที่กำหนด
        currentSymbolObject = Instantiate(
            prefabToSpawn,
            symbolSpawnPoint.position,
            symbolSpawnPoint.rotation,
            symbolSpawnPoint
        );

        // ให้ใช้ตำแหน่งและ Rotation ของ Spawn Point
        currentSymbolObject.transform.localPosition =
            Vector3.zero;

        currentSymbolObject.transform.localRotation =
            Quaternion.identity;
    }
}