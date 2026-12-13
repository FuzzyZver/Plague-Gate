using UnityEngine;
using Leopotam.Ecs;

public class RaceSystem: Injects, IEcsRunSystem
{
    public void Run()
    {
        if (!RealtimeData.RaceEntity.Has<PhaseLockFlag>())
        {
            EcsWorld.NewEntity().Get<TravelerGenerateEvent>();
            RealtimeData.RaceEntity.Get<PhaseLockFlag>();
        }
    }
}
