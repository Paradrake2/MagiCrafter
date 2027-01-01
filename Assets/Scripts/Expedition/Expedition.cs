using UnityEngine;

public class Expedition : MonoBehaviour
{
    #region Singleton
    public static Expedition Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            Instance = this;
        }
    }
    #endregion
    // TODO : Make it so max floors reached are saved and player can continue from any reached floor

    public Map currentMap;
    public Encounter currentEncounter;
    [SerializeField] private int currentFloor = 0; // level of difficulty to encounter
    [SerializeField] private int currentStage = 0; // progression within the current floor, how many encounters have been completed during the current run
    public Player player;
    private bool expeditionActive;
    public void StartExpedition()
    {
        if (expeditionActive)
        {
            Debug.Log("Expedition already active.");
            return;
        }
        Debug.Log("Starting Expedition");
        ResetExpedition();
        Debug.Log("Expedition reset");
        expeditionActive = true;
        player.SetExpeditionStats();
        RunEncounter();
    }
    private void ProgressStage()
    {
        currentStage++;
    }
    private void ProgressFloor()
    {
        currentFloor++;
        currentStage = 1;
    }
    public void ProgressEncounter()
    {
        ProgressStage();
        if (currentMap.ShouldProgressFloor(currentStage))
        {
            ProgressFloor();
        }
        RunEncounter();
    }
    public void ResetExpedition()
    {
        currentFloor = 1;
        currentStage = 1;
        currentEncounter = null;
    }
    public void RunEncounter()
    {
        Debug.Log("Running Encounter on Floor: " + currentFloor + ", Stage: " + currentStage + ", Map: " + currentMap.name);
        currentEncounter = Instantiate(currentMap.GetRandomEncounter());
        if (currentEncounter != null)
        {
            currentEncounter.RunEncounter(currentMap, currentStage, currentFloor);
        }
    }
    public void EndExpedition()
    {
        expeditionActive = false;
    }
    public void EncounterDefeated()
    {
        ProgressEncounter();
    }
}
