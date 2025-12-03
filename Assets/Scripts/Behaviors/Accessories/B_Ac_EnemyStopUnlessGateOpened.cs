using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using Sirenix.OdinInspector;

public class B_Ac_EnemyStopUnlessGateOpened : MonoBehaviour
{
    [Header("Gate Reference")]
    [SerializeField] private B_PII_Gate gateScript;
    
    [Header("Enemy Configuration")]
    [SerializeField] private List<GameObject> enemyGameObjects = new List<GameObject>();
    
    private List<NavMeshAgent> enemyNavMeshAgents = new List<NavMeshAgent>();
    private bool hasBeenActivated = false; // Flag to track if enemies have been activated once
    
    private void Start()
    {
        // Initialize enemy NavMesh agents list and stop them initially
        InitializeEnemyAgents();
        StopAllEnemyAgents();
    }
    
    private void Update()
    {
        // Check gate conditions and update enemy movement accordingly
        CheckGateConditionsAndUpdateEnemies();
    }
    
    private void InitializeEnemyAgents()
    {
        enemyNavMeshAgents.Clear();
        
        foreach (GameObject enemyObj in enemyGameObjects)
        {
            if (enemyObj != null)
            {
                NavMeshAgent agent = enemyObj.GetComponent<NavMeshAgent>();
                if (agent != null)
                {
                    enemyNavMeshAgents.Add(agent);
                }
                else
                {
                    Debug.LogWarning($"Enemy GameObject '{enemyObj.name}' does not have a NavMeshAgent component!");
                }
            }
        }
    }
    
    private void StopAllEnemyAgents()
    {
        foreach (NavMeshAgent agent in enemyNavMeshAgents)
        {
            if (agent != null && agent.gameObject.activeInHierarchy)
            {
                agent.isStopped = true;
            }
        }
    }
    
    private void ResumeAllEnemyAgents()
    {
        foreach (NavMeshAgent agent in enemyNavMeshAgents)
        {
            if (agent != null && agent.gameObject.activeInHierarchy)
            {
                agent.isStopped = false;
            }
        }
    }
    
    private void CheckGateConditionsAndUpdateEnemies()
    {
        if (gateScript == null || hasBeenActivated)
        {
            return;
        }
        
        // If gate is open and not moving, allow enemies to move (one-time activation)
        if (gateScript.IsGateOpen && !gateScript.IsMoving)
        {
            ResumeAllEnemyAgents();
            hasBeenActivated = true; // Mark as activated so this won't happen again
        }
        // Don't stop enemies once they've been activated
    }
    
    // Method to add enemy at runtime
    [Button("Add Enemy")]
    public void AddEnemy(GameObject enemyObj)
    {
        if (enemyObj != null && !enemyGameObjects.Contains(enemyObj))
        {
            enemyGameObjects.Add(enemyObj);
            
            NavMeshAgent agent = enemyObj.GetComponent<NavMeshAgent>();
            if (agent != null && !enemyNavMeshAgents.Contains(agent))
            {
                enemyNavMeshAgents.Add(agent);
                if (agent.gameObject.activeInHierarchy)
                {
                    // Only stop new enemy if gate hasn't been activated yet
                    agent.isStopped = !hasBeenActivated;
                }
            }
        }
    }
    
    // Method to remove enemy at runtime
    [Button("Remove Enemy")]
    public void RemoveEnemy(GameObject enemyObj)
    {
        if (enemyObj != null && enemyGameObjects.Contains(enemyObj))
        {
            enemyGameObjects.Remove(enemyObj);
            
            NavMeshAgent agent = enemyObj.GetComponent<NavMeshAgent>();
            if (agent != null && enemyNavMeshAgents.Contains(agent))
            {
                enemyNavMeshAgents.Remove(agent);
            }
        }
    }
}
