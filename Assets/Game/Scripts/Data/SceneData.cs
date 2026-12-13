using UnityEngine;
using Unity.Cinemachine;

/// <summary>Точка доступа к объектам сцены из систем.</summary>
public class SceneData : MonoBehaviour
{
    //вероятно заменится в будущем на синемашин
    public Camera Camera;
    public CallView CallView;

    [Header("Camera windows (left to right)")]
    public CinemachineCamera[] WindowCameras;
    public Transform[] WindowTravelerPoints;

    public Transform TravelersSpawnPoint;
    public Transform TravelersStayPointOne;
    public Transform TravelersStayPointTwo;
    public Transform TravelersDespawPoint;
}
