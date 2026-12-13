using UnityEngine;
using Leopotam.Ecs;

public class TravelerGenerationSystem : Injects, IEcsRunSystem
{
    private EcsFilter<TravelerGenerateEvent> _travelerGenerateEventFilter;
    public void Run()
    {
        foreach(var i in _travelerGenerateEventFilter)
        {
            int travelerCount = GameConfig.TravelersConfig.TravelersPerDay;
            for(int j = 0; j < travelerCount; j++)
            {
                TravelerActor traveler = Object.Instantiate(GameConfig.TravelersConfig.TravelerPrefab, SceneData.TravelersSpawnPoint);
                traveler.Init(EcsWorld);
                var travelerEntity = traveler.GetEntity();
                travelerEntity.Get<TravelerComponent>();
                travelerEntity.Get<MoveSpeedComponent>().Value = GameConfig.TravelersConfig.WalkSpeed;
                travelerEntity.Get<QueuedFlag>().QueueIndex = j;
            }
            Debug.Log($"Generated {travelerCount} travelers.");
        }
    }
}
