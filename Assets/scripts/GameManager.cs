using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;


public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Exploration,
        Battle,
        Menu
    }

    public GameState CurrentState;

    public List<Character> playerParty;

    public List<Equipment> partyEquipment;

    private EncounterTrigger currentEncounter;

    public static GameManager Instance;

    public Encounter testEncounter;

    public PlayerInput playerInput;

    [Header("Managers")]
    public WorldManager worldManager;
    public BattleManager battleManager;
    public MenuManager menuManager;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnterExploration();
    }

    void Awake()
{
    Instance = this;
}

    public void EnterExploration()
{
    CurrentState = GameState.Exploration;
    worldManager.enabled = true;
    battleManager.enabled = false;
    menuManager.enabled = false;
    Debug.Log("Entered Exploration mode");
    playerInput.SwitchCurrentActionMap("Player");
}

    public void EndEncounter(bool playersWon)
{
    if (playersWon && currentEncounter != null)
    {
        currentEncounter.gameObject.SetActive(false);
    }

    currentEncounter = null;

    EnterExploration();
}

public void EnterBattle(Encounter encounter, EncounterTrigger trigger)
{
    currentEncounter = trigger;

    CurrentState = GameState.Battle;
    worldManager.enabled = false;
    battleManager.enabled = true;

     battleManager.StartBattle(
        playerParty,
        encounter
    );
    Debug.Log("Entered Battle mode");
}

public void EnterMenu()
    {
        CurrentState = GameState.Menu;
        worldManager.enabled = false;
        battleManager.enabled = false;
        menuManager.enabled = true;

        Debug.Log("entered menu");
        playerInput.SwitchCurrentActionMap("UI");
    }

public void ExitMenu()
    {
        menuManager.EndMenu();
    }

}
