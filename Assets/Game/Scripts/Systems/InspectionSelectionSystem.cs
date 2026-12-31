using UnityEngine;
using Leopotam.Ecs;

public class InspectionSelectionSystem: Injects, IEcsRunSystem
{
    private EcsFilter<InspectionClickEvent> _inspectionClickEventFilter;
    
    public void Run()
    {
        var raceEntity = RealtimeData.RaceEntity;
        if (!raceEntity.Has<InspectionModeFlag>()) return;

        foreach (int i in _inspectionClickEventFilter)
        {
            var inspectionFieldView = _inspectionClickEventFilter.Get1(i).InspectionField;
            if (inspectionFieldView != null)
            {
                ref var inspectionSelComp = ref raceEntity.Get<InspectionSelectionRef>();
                Debug.Log($"[INSPECTION SELECTION SYSTEM] Clicked on {inspectionFieldView.GetDocumentType()} | {inspectionFieldView.GetDocField()}");
                SelectionField(ref inspectionSelComp, inspectionFieldView);
            }
        }
    }

    private void SelectionField(ref InspectionSelectionRef inspectionSelComp, InspectionFieldView inspectionFieldView)
    {
        if (inspectionSelComp.First == null)
            inspectionSelComp.First = inspectionFieldView;
        else if (inspectionSelComp.First == inspectionFieldView)
        {
            inspectionSelComp.First = null;
            if (inspectionSelComp.Second != null)
            {
                inspectionSelComp.First = inspectionSelComp.Second;
                inspectionSelComp.Second = null;
            }
        }
        else if (inspectionSelComp.First != null && inspectionSelComp.Second == null)
        {
            inspectionSelComp.Second = inspectionFieldView;
            EcsWorld.NewEntity().Get<CompareFieldEvent>();
        }
        else if (inspectionSelComp.Second == inspectionFieldView)
            inspectionSelComp.Second = null;
        else
        {
            inspectionSelComp.First = inspectionSelComp.Second;
            inspectionSelComp.Second = inspectionFieldView;
            EcsWorld.NewEntity().Get<CompareFieldEvent>();
        }
    }
}
