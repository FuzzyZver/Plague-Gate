using UnityEngine;
using Leopotam.Ecs;

public class MoveCharactersSystem : Injects, IEcsRunSystem
{
    private EcsFilter<MoveToPointEvent> _moveToPointFilter;
    private EcsFilter<TransformRef, MoveSpeedComponent, MoveTargetComponent> _movingFilter;

    public void Run()
    {
        foreach (var i in _moveToPointFilter)
        {
            ref var moveEvent = ref _moveToPointFilter.Get1(i);
            if (!moveEvent.Character.IsAlive()) continue;

            moveEvent.Character.Get<MoveTargetComponent>().Point = moveEvent.Point;
            moveEvent.Character.Get<MoveFlag>();
        }

        float arriveDistance = GameConfig.TravelersConfig.ArriveDistance;

        foreach (var i in _movingFilter)
        {
            var transform = _movingFilter.Get1(i).Value;
            float speed = _movingFilter.Get2(i).Value;
            Vector2 target = _movingFilter.Get3(i).Point;

            Vector2 next = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
            transform.position = new Vector3(next.x, next.y, transform.position.z);

            if ((next - target).sqrMagnitude <= arriveDistance * arriveDistance)
            {
                var entity = _movingFilter.GetEntity(i);
                entity.Del<MoveTargetComponent>();
                entity.Del<MoveFlag>();
                EcsWorld.NewEntity().Get<ArrivedEvent>().Character = entity;
            }
        }
    }
}
