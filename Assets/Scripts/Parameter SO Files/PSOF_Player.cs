using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Player Parameter SO File", menuName = "Parameters/Player Parameter")]
public class PSOF_Player : ScriptableObject
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float smoothSpeed = 0.125f;

    [Header("Status")]
    [SerializeField] private bool holdingItem = false;
    [SerializeField] private int waxCollectCount = 0;
    [SerializeField] private float playerHealth = 100f;
    [SerializeField] private float playerMaxHealth = 100f;
    [SerializeField] private float currentMoveSpeed = 0f;
    [SerializeField] private PlayerToolState currentPlayerToolState = PlayerToolState.CARRY;

    [Header("Tool States")]
    [SerializeField] private List<PlayerToolState> availableToolStates = new List<PlayerToolState>();
    public List<PlayerToolState> AvailableToolStates => availableToolStates;

    [Header("Build Material References")]
    [SerializeField] private int playerBuildMaterialCount = 0;

    [Header("Cursor Hover Detection")]
    [SerializeField] private GameObject objectUnderCursor;
    public GameObject ObjectUnderCursor { get => objectUnderCursor; }
    public int PlayerBuildMaterialCount { get => playerBuildMaterialCount; }

    public float MoveSpeed { get => moveSpeed; }
    public float SmoothSpeed { get => smoothSpeed; }
    public bool HoldingItem { get => holdingItem; }
    public int WaxCollectCount { get => waxCollectCount; }
    public float PlayerHealth { get => playerHealth; }
    public float PlayerMaxHealth { get => playerMaxHealth; }
    public float CurrentMoveSpeed { get => currentMoveSpeed; }
    public PlayerToolState CurrentPlayerToolState { get => currentPlayerToolState; }

    public List<PlayerToolState> GetAvailableToolStates() => availableToolStates;

    [Header("Interaction State")]
    [SerializeField] private B_PlayerInteractiveItem closestInteractiveItem;   
    public B_PlayerInteractiveItem ClosestInteractiveItem { get => closestInteractiveItem; }
    [Header("Closest Object")]
    [SerializeField] private GameObject closestObjectToInteract;
    public GameObject ClosestObjectToInteract { get => closestObjectToInteract; }
    
    [Header("Tower State")]
    [SerializeField] private B_Tower closestTower;
    public B_Tower ClosestTower { get => closestTower; }

    [Header("Tower Material State")]
    [SerializeField] private B_TowerMaterial closestTowerMaterial;
    public B_TowerMaterial ClosestTowerMaterial { get => closestTowerMaterial; }

    public void AssignFromPlayer(B_Player player)
    {
        if (player == null) return;
        moveSpeed = player.MoveSpeed;
        smoothSpeed = player.SmoothSpeed;
        holdingItem = player.IsHoldingItem;
        waxCollectCount = player.WaxCollectCount;
        playerHealth = player.PlayerHealth;
        playerMaxHealth = player.PlayerMaxHealth;
        currentMoveSpeed = player.CurrentMoveSpeed;
        currentPlayerToolState = player.CurrentPlayerToolState;
        availableToolStates = new List<PlayerToolState>(player.AvailableToolStates);
        closestInteractiveItem = player.ClosestInteractiveItem;
        closestTowerMaterial = player.ClosestTowerMaterial;
        closestObjectToInteract = player.ClosestObjectToInteract;
        playerBuildMaterialCount = player.PlayerBuildMaterialCount;
        closestTower = player.ClosestTower;
        objectUnderCursor = player.ObjectUnderCursor;
    }

    public void OnPlayerHealthChanged(float value)
    {
        if (playerHealth != value)
        {
            playerHealth = value;
            // Additional logic if needed
        }
    }
    public void OnPlayerMaxHealthChanged(float value)
    {
        if (playerMaxHealth != value)
        {
            playerMaxHealth = value;
            // Additional logic if needed
        }
    }
    public void OnWaxCollectCountChanged(int value)
    {
        if (waxCollectCount != value)
        {
            waxCollectCount = value;
            // Additional logic if needed
        }
    }
    public void OnHoldingItemChanged(bool value)
    {
        if (holdingItem != value)
        {
            holdingItem = value;
            // Additional logic if needed
        }
    }
    public void OnCurrentMoveSpeedChanged(float value)
    {
        if (currentMoveSpeed != value)
        {
            currentMoveSpeed = value;
            // Additional logic if needed
        }
    }
    public void OnCurrentPlayerToolStateChanged(PlayerToolState value)
    {
        if (currentPlayerToolState != value)
        {
            currentPlayerToolState = value;
            // Additional logic if needed
        }
    }

    public void OnAvailableToolStatesChanged(List<PlayerToolState> value)
    {
        availableToolStates = new List<PlayerToolState>(value);
        // Additional logic if needed
    }

    public void OnClosestInteractiveItemChanged(B_PlayerInteractiveItem value)
    {
        closestInteractiveItem = value;
    }

    public void OnClosestObjectToInteractChanged(GameObject value)
    {
        closestObjectToInteract = value;
    }

    public void OnClosestTowerMaterialChanged(B_TowerMaterial value)
    {
        closestTowerMaterial = value;
    }

    public void OnPlayerBuildMaterialCountChanged(int value)
    {
        if (playerBuildMaterialCount != value)
        {
            playerBuildMaterialCount = value;
            // Additional logic if needed
        }
    }

    public void OnClosestTowerChanged(B_Tower value)
    {
        closestTower = value;
    }

    public void OnObjectUnderCursorChanged(GameObject value)
    {
        if (objectUnderCursor != value)
        {
            objectUnderCursor = value;
            // Additional logic if needed
        }
    }
}
