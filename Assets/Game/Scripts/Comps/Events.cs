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

public struct ArrivedEvent { }
