using UnityEngine;
using Leopotam.Ecs;

// ═══ EVENT ═══ одно-кадровые сообщения. Каждое — в .OneFrame<...>() в EcsInclude.

public struct TravelerGenerateEvent { }
public struct NextTravelerEvent { }
public struct AwayTravelerEvent
{
    public Verdict Verdict;
}

public struct MoveToPointEvent
{
    public Vector3 Point;
    public EcsEntity Character;
}

public struct LeftInputEvent { }
public struct RightInputEvent { }

public struct ArrivedEvent
{
    public EcsEntity Character;
}

////////////////////////////////////////////////////////////////////

public struct InspectionModeEvent { } //Заготовка на будущее для on/of режима проверки
public struct CompareFieldEvent { }

public struct InspectionClickEvent
{
    public InspectionFieldView InspectionField;
}

public struct InspectionEnterEvent
{
    public InspectionFieldView InspectionField;
}

public struct InspectionExitEvent
{
    public InspectionFieldView InspectionField;
}

////////////////////////////////////////////////////////////////////

public struct BeginDragDocumentEvent
{
    public DocumentView DocumentView;
    public Vector2 MousePosition;
}

public struct DragDocumentEvent
{
    public DocumentView DocumentView;
    public Vector2 MousePosition;
}

public struct EndDragDocumentEvent
{
    public DocumentView DocumentView;
}

////////////////////////////////////////////////////////////////////
