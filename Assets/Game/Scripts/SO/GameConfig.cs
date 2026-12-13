using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Configs/GameConfig")]
public class GameConfig : ScriptableObject
{
    public InputConfig InputConfig;
    public CameraConfig CameraConfig;
    public TravelersConfig TravelersConfig;
}
