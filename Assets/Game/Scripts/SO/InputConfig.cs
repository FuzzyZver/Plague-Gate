using UnityEngine;

[CreateAssetMenu(fileName = "InputConfig", menuName = "Configs/InputConfig")]
public class InputConfig : ScriptableObject
{
    [Header("Action names in InputSystem_Actions")]
    public string LeftKeyTag = "Left";
    public string RightKeyTag = "Right";
}
