using UnityEngine;
using Leopotam.Ecs;

public class TravelerActor: Actor
{
    [SerializeField] private Transform _transform;

    public override void ExpandEntity(EcsEntity entity)
    {
        entity.Get<TravelerFlag>();
        entity.Get<TravelerComponent>();
        entity.Get<TransformRef>().Value = _transform;
    }
}
