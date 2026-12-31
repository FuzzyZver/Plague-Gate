using UnityEngine;
using Leopotam.Ecs;

public class EcsInclude : MonoBehaviour
{
    [SerializeField] private UI _ui;
    [SerializeField] private GameConfig _gameConfig;
    [SerializeField] private SceneData _sceneData;
    private RealtimeData _realtimeData = new RealtimeData();
    private EcsWorld _world;
    private EcsSystems _systems;

    public void Awake()
    {
        _world = new EcsWorld();
        _systems = new EcsSystems(_world);

        _systems
            //Add (new ...
            .Add(new InitSystem())
            .Add(new InputSystem())
            .Add(new CameraTrachingSystem())
            .Add(new RaceSystem())
            .Add(new TravelerGenerationSystem())
            .Add(new HealthTravelerGenerationSystem())
            .Add(new ManagingTravelersSystem())
            .Add(new MoveCharactersSystem())
            .Add(new InspectionSelectionSystem())
            .Add(new DocumentPresentationSystem())
            .Add(new DocumentDragSystem())

            //OneFrame<..
            .OneFrame<TravelerGenerateEvent>()
            .OneFrame<NextTravelerEvent>()
            .OneFrame<MoveToPointEvent>()
            .OneFrame<LeftInputEvent>()
            .OneFrame<RightInputEvent>()
            .OneFrame<ArrivedEvent>()
            .OneFrame<CompareFieldEvent>()
            .OneFrame<InspectionClickEvent>()
            .OneFrame<InspectionEnterEvent>()
            .OneFrame<InspectionExitEvent>()
            .OneFrame<AwayTravelerEvent>()
            .OneFrame<InspectionModeEvent>()
            .OneFrame<BeginDragDocumentEvent>()
            .OneFrame<DragDocumentEvent>()
            .OneFrame<EndDragDocumentEvent>()

            .Inject(_world)
            .Inject(_gameConfig)
            .Inject(_ui)
            .Inject(_sceneData)
            .Inject(_realtimeData)

            .Init();
    }

    public void Update()
    {
        _systems.Run();
    }

    public void OnDestroy()
    {
        if (_systems != null)
        {
            _systems.Destroy();
            _systems = null;
        }
        if (_world != null)
        {
            _world.Destroy();
            _world = null;
        }
    }
}
