using UnityEngine;

public enum AnimalType { Deer, Fox, Wolf }

// Factory pattern: the ONE place where animals are created.
// Nobody else calls Instantiate for animals.
//
// HOW TO MOVE THE GREEN BOX: it is centred on THIS object. Select "AnimalFactory" in the
// Hierarchy and change its Position (or drag it in the Scene view). Change "Area Size" to
// make the box wider or deeper. Animals stand with their feet inside the box.
public class AnimalFactory : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject deerPrefab;
    public GameObject foxPrefab;
    public GameObject wolfPrefab;

    [Header("Forest area (the green box, centred on this object)")]
    [Tooltip("Width and depth of the box. Keep the depth small (0.2) so animals stay on the grass line.")]
    public Vector2 areaSize = new Vector2(16f, 0.2f);

    [Tooltip("Minimum distance between two animals when they spawn, so they don't overlap.")]
    public float minSpacing = 1.6f;

    [Header("Wolf")]
    [Tooltip("Predefined position of the wolf. Only its X is used; it always stands on the same grass line.")]
    public Transform wolfSpawnPoint;

    [Tooltip("Optional: parent object that keeps the Hierarchy tidy.")]
    public Transform container;

    public float MinX => transform.position.x - areaSize.x * 0.5f;
    public float MaxX => transform.position.x + areaSize.x * 0.5f;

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
        if (animal != null) animal.SetBounds(MinX, MaxX);

        return go;
    }

    public GameObject CreateAtRandomPosition(AnimalType type)
    {
        return Create(type, RandomPosition());
    }

    public GameObject CreateWolf()
    {
        float x = wolfSpawnPoint != null ? wolfSpawnPoint.position.x : MaxX;
        return Create(AnimalType.Wolf, new Vector2(x, transform.position.y));
    }

    public Vector2 RandomPosition()
    {
        Vector2 pos = transform.position;

        // Try a few times to find a spot that isn't on top of another animal.
        for (int i = 0; i < 30; i++)
        {
            pos = new Vector2(
                Random.Range(MinX, MaxX),
                transform.position.y + Random.Range(-areaSize.y * 0.5f, areaSize.y * 0.5f));

            if (IsFree(pos)) break;
        }
        return pos;
    }

    bool IsFree(Vector2 pos)
    {
        foreach (Animal animal in Animal.All)
            if (Mathf.Abs(animal.transform.position.x - pos.x) < minSpacing)
                return false;
        return true;
    }

    // Always visible in the Scene view (turn on the Gizmos button if you can't see it).
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector3(areaSize.x, Mathf.Max(areaSize.y, 0.05f), 0f));

        if (wolfSpawnPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(new Vector3(wolfSpawnPoint.position.x, transform.position.y, 0f), 0.3f);
        }
    }
}
