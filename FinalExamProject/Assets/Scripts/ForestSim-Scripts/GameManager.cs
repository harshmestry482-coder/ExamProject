using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public AnimalFactory factory;

    [Tooltip("Drag the 'Spawn Wolf' UI button here. The script hooks up the click for you.")]
    public Button spawnWolfButton;

    [Min(0)] public int deerCount = 5;
    [Min(0)] public int foxCount = 3;

    bool wolfSpawned;

    void Start()
    {
        for (int i = 0; i < deerCount; i++) factory.CreateAtRandomPosition(AnimalType.Deer);
        for (int i = 0; i < foxCount; i++)  factory.CreateAtRandomPosition(AnimalType.Fox);

        if (spawnWolfButton != null) spawnWolfButton.onClick.AddListener(SpawnWolf);
    }

    void OnDestroy()
    {
        if (spawnWolfButton != null) spawnWolfButton.onClick.RemoveListener(SpawnWolf);
    }

    // The wolf only ever appears when the player clicks the button.
    public void SpawnWolf()
    {
        if (wolfSpawned) return;
        wolfSpawned = true;

        factory.CreateWolf();

        if (spawnWolfButton != null) spawnWolfButton.interactable = false;
    }
}
