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

        //Init Documents
        var docScreen = UI.DocumentsScreen;
        docScreen.TravelPassView.Init(EcsWorld);
        docScreen.BirthRecordView.Init(EcsWorld);
        docScreen.HealthCertificateView.Init(EcsWorld);
        foreach (InspectionFieldView inspectionFieldView in docScreen.TravelPassView.Fields)
        {
            inspectionFieldView.Init(EcsWorld);
        }
        foreach (InspectionFieldView inspectionFieldView in docScreen.BirthRecordView.Fields)
        {
            inspectionFieldView.Init(EcsWorld);
        }
        foreach (InspectionFieldView inspectionFieldView in docScreen.HealthCertificateView.Fields)
        {
            inspectionFieldView.Init(EcsWorld);
        }
    }
}
