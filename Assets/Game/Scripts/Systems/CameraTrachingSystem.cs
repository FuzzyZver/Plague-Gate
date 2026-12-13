using UnityEngine;
using Unity.Cinemachine;
using Leopotam.Ecs;

public class CameraTrachingSystem : Injects, IEcsInitSystem, IEcsRunSystem
{
    private const int ActivePriority = 1;
    private const int InactivePriority = 0;

    private EcsFilter<LeftInputEvent> _leftInputEventFilter;
    private EcsFilter<RightInputEvent> _rightInputEventFilter;
    private EcsFilter<AtDeskFlag> _atDeskFlagFilter;
    private CinemachineCamera[] _windows;

    public void Init()
    {
        _windows = SceneData.WindowCameras;
        if (_windows == null || _windows.Length == 0)
        {
            Debug.LogError("[CAMERA] No window cameras assigned in SceneData!");
            return;
        }

        var cameraConfig = GameConfig.CameraConfig;
        var brain = SceneData.Camera.GetComponent<CinemachineBrain>();
        if (brain != null)
            brain.DefaultBlend = new CinemachineBlendDefinition(cameraConfig.BlendStyle, cameraConfig.BlendTime);
        else
            Debug.LogError("[CAMERA] CinemachineBrain is missing on SceneData.Camera!");

        RealtimeData.WindowIndex = Mathf.Clamp(cameraConfig.StartWindowIndex, 0, _windows.Length - 1);
        ApplyWindow();
    }

    public void Run()
    {
        if (_windows == null || _windows.Length == 0) return;

        int step = 0;
        if (!_leftInputEventFilter.IsEmpty()) step--;
        if (!_rightInputEventFilter.IsEmpty()) step++;
        if (step == 0) return;

        int next = Mathf.Clamp(RealtimeData.WindowIndex + step, 0, _windows.Length - 1);
        if (next == RealtimeData.WindowIndex) return;

        RealtimeData.WindowIndex = next;
        ApplyWindow();
        MoveTravelerToWindow();
    }

    private void ApplyWindow()
    {
        for (int i = 0; i < _windows.Length; i++)
            _windows[i].Priority = i == RealtimeData.WindowIndex ? ActivePriority : InactivePriority;
    }

    private void MoveTravelerToWindow()
    {
        var points = SceneData.WindowTravelerPoints;
        int index = RealtimeData.WindowIndex;
        if (points == null || index >= points.Length || points[index] == null) return;

        foreach (var i in _atDeskFlagFilter)
        {
            EcsWorld.NewEntity().Get<MoveToPointEvent>() = new MoveToPointEvent
            {
                Point = points[index].position,
                Character = _atDeskFlagFilter.GetEntity(i)
            };
        }
    }
}
