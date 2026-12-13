using Input = UnityEngine.InputSystem.InputSystem;
using UnityEngine.InputSystem;
using UnityEngine;
using Leopotam.Ecs;

public class InputSystem : Injects, IEcsInitSystem, IEcsDestroySystem
{
    private InputAction _leftInputAction;
    private InputAction _rightInputAction;

    public void Init()
    {
        string leftKeyTag = GameConfig.InputConfig.LeftKeyTag;
        _leftInputAction = Input.actions.FindAction(leftKeyTag);
        if (_leftInputAction != null)
        {
            _leftInputAction.performed += OnLeftKeyPress;
            _leftInputAction.Enable();
        }
        else
            Debug.LogError($"[INPUT SYSTEM] Key tag |{leftKeyTag}| for left is not recognized!" +
                           "Please check Input Config or Input System Settings!");

        string rightKeyTag = GameConfig.InputConfig.RightKeyTag;
        _rightInputAction = Input.actions.FindAction(rightKeyTag);
        if (_rightInputAction != null)
        {
            _rightInputAction.performed += OnRightKeyPress;
            _rightInputAction.Enable();
        }
        else
            Debug.LogError($"[INPUT SYSTEM] Key tag |{rightKeyTag}| for right is not recognized!" +
                           "Please check Input Config or Input System Settings!");
    }

    public void Destroy()
    {
        if (_leftInputAction != null)
            _leftInputAction.performed -= OnLeftKeyPress;
        if (_rightInputAction != null)
            _rightInputAction.performed -= OnRightKeyPress;
    }

    private void OnLeftKeyPress(InputAction.CallbackContext callbackContext)
    {
        EcsWorld.NewEntity().Get<LeftInputEvent>();
    }

    private void OnRightKeyPress(InputAction.CallbackContext callbackContext)
    {
        EcsWorld.NewEntity().Get<RightInputEvent>();
    }
}
