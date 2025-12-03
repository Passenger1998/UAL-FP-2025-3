using UnityEngine;

[CreateAssetMenu(fileName = "Scene Enemy Total Progress Parameter SO File", menuName = "Parameters/Scene Enemy Total Progress Parameter")]
public class PSOF_SceneEnemyTotalProgress : ScriptableObject
{
    [SerializeField] private int currentEnemyCount = 0;
    public int CurrentEnemyCount { get { return currentEnemyCount; }}
    [SerializeField] private int totalEnemyCount = 0;
    public int TotalEnemyCount { get { return totalEnemyCount; }}

    public void OnCurrentEnemyCountChanged(int newCurrentEnemyCount)
    {
        currentEnemyCount = newCurrentEnemyCount;
    }

    public void OnTotalEnemyCountChanged(int newTotalEnemyCount)
    {
        totalEnemyCount = newTotalEnemyCount;
    }
}
