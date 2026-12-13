using UnityEngine;

[CreateAssetMenu(fileName = "TravelersConfig", menuName = "Configs/TravelersConfig")]
public class TravelersConfig : ScriptableObject
{
    public TravelerActor TravelerPrefab;
    public int TravelersPerDay = 5;

    [Header("Movement")]
    public float WalkSpeed = 2f;
    public float ArriveDistance = 0.01f;
}
