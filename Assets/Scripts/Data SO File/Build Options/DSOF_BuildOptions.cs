using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct BuildOptionAccessStatus
{
    public B_Tower TowerScript;
    public bool IsAccessible;
}

[CreateAssetMenu(menuName = "Data SO File SO/Build Options", fileName = "Build Options")]
public class DSOF_BuildOptions : ScriptableObject
{
    [Header("Prefabs used for build options")]
    [Tooltip("List of prefabs used as build options in the game")]
    [SerializeField] private List<GameObject> towerBuildOptionsPrefabList = new List<GameObject>();
    public List<GameObject> TowerBuildOptionsPrefabList => towerBuildOptionsPrefabList;

}
