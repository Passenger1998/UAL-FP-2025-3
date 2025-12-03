using UnityEngine;

[CreateAssetMenu(fileName = "Player Performance Data", menuName = "Data SO File/Player Performance Data")]
public class DSOF_PlayerPerformance : ScriptableObject
{
    [Header("Player Speed Settings")]
    [SerializeField] private float playerNormalSpeed = 5.0f;
    public float PlayerNormalSpeed { get { return playerNormalSpeed; } }
    [SerializeField] private float playerSlowSpeed = 2.0f;
    public float PlayerSlowSpeed { get { return playerSlowSpeed; } }
}