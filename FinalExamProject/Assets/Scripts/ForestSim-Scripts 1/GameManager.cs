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
        // The wolf must only exist after the button is clicked. If a Wolf was left in the
        // scene by mistake, hide it.
        foreach (Wolf stray in FindObjectsByType<Wolf>(FindObjectsSortMode.None))
            stray.gameObject.SetActive(false);

        for (int i = 0; i < deerCount; i++) factory.CreateAtRandomPosition(AnimalType.Deer);
        for (int i = 0; i < foxCount; i++)  factory.CreateAtRandomPosition(AnimalType.Fox);

        if (spawnWolfButton != null) spawnWolfButton.onClick.AddListener(SpawnWolf);
    }

    void OnDestroy()
    {
        if (spawnWolfButton != null) spawnWolfButton.onClick.RemoveListener(SpawnWolf);
    }

    // The wolf appears ONCE, only when the player clicks the button, and stays afterwards.
    public void SpawnWolf()
    {
        if (wolfSpawned) return;
        wolfSpawned = true;

        factory.CreateWolf();

        if (spawnWolfButton != null) spawnWolfButton.interactable = false;
    }
}
