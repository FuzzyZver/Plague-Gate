using UnityEngine;
using Unity.Cinemachine;

[CreateAssetMenu(fileName = "CameraConfig", menuName = "Configs/CameraConfig")]
public class CameraConfig : ScriptableObject
{
    public int StartWindowIndex;

    [Header("Window switch")]
    public CinemachineBlendDefinition.Styles BlendStyle = CinemachineBlendDefinition.Styles.EaseInOut;
    public float BlendTime = 0.6f;
}
