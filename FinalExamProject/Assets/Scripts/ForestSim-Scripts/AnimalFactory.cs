using UnityEngine;

public enum AnimalType { Deer, Fox, Wolf }

// Factory pattern: the ONE place where animals are created.
// Nobody else calls Instantiate for animals.
public class AnimalFactory : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject deerPrefab;
    public GameObject foxPrefab;
    public GameObject wolfPrefab;

    [Header("Forest area (world units)")]
    // Defaults match the ground in SampleScene: flat grass from x = -2 to 20, top surface at y = -3.4.
    // Animal sprites use a BOTTOM pivot, so Y is where the feet stand.
    public Vector2 areaMin = new Vector2(-1f, -3.3f);
    public Vector2 areaMax = new Vector2(15f, -2.9f);

    [Header("Wolf")]
    public Transform wolfSpawnPoint;          // the predefined position

    [Tooltip("Optional: parent object that keeps the Hierarchy tidy.")]
    public Transform container;

    public GameObject Create(AnimalType type, Vector2 position)
    {
        GameObject prefab;
        switch (type)
        {
            case AnimalType.Deer: prefab = deerPrefab; break;
            case AnimalType.Fox:  prefab = foxPrefab;  break;
            default:              prefab = wolfPrefab; break;
        }

        if (prefab == null)
        {
            Debug.LogError($"AnimalFactory: no prefab assigned for {type}.", this);
            return null;
        }

        GameObject go = Instantiate(prefab, position, Quaternion.identity, container);

        Animal animal = go.GetComponent<Animal>();
        if (animal != null) animal.SetBounds(areaMin.x, areaMax.x);

        return go;
    }

    public GameObject CreateAtRandomPosition(AnimalType type)
    {
        return Create(type, RandomPosition());
    }

    public GameObject CreateWolf()
    {
        Vector2 pos = wolfSpawnPoint != null ? (Vector2)wolfSpawnPoint.position : new Vector2(areaMax.x, areaMin.y);
        return Create(AnimalType.Wolf, pos);
    }

    public Vector2 RandomPosition()
    {
        return new Vector2(
            Random.Range(areaMin.x, areaMax.x),
            Random.Range(areaMin.y, areaMax.y));
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 center = (areaMin + areaMax) * 0.5f;
        Vector3 size = areaMax - areaMin;
        Gizmos.DrawWireCube(center, size);
    }
}
