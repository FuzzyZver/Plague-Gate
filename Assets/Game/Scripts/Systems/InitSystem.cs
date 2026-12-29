using UnityEngine;
using Leopotam.Ecs;

public class InitSystem : Injects, IEcsPreInitSystem
{    
    public void PreInit()
    {
        RealtimeData.RaceEntity = EcsWorld.NewEntity();
        RealtimeData.RaceEntity.Get<RunFlag>();

        RealtimeData.CurrentDay = 1;
        RealtimeData.DayPhase = DayPhase.Morning;
        RealtimeData.ScreenId = ScreenId.None;
        RealtimeData.GameOverReason = GameOverReason.None;
        RealtimeData.Season = Season.Autumn;
        RealtimeData.Weather = Weather.Clear;
        RealtimeData.DayLight = DayLight.Noon;
        RealtimeData.RatLevel = RatLevel.None;

        SceneData.CallView.Init(EcsWorld);
    }
}
