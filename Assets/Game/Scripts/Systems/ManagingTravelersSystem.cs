using UnityEngine;
using Leopotam.Ecs;

public class ManagingTravelersSystem : Injects, IEcsRunSystem
{
    private EcsFilter<NextTravelerEvent> _nextTravelerEventFilter;
    private EcsFilter<AwayTravelerEvent> _awayTravelerEventFilter;
    private EcsFilter<QueuedFlag> _queuedFlagFilter;
    private EcsFilter<AtDeskFlag> _atDeskFlagFilter;

    public void Run()
    {
        foreach (var i in _nextTravelerEventFilter)
        {
            if(_atDeskFlagFilter.GetEntitiesCount() > 0)
            {
                Debug.Log("[MANAGING TRAVELERS SYSTEM] Traveler is already at the desk.");
                continue;
            }
            foreach (var j in _queuedFlagFilter)
            {
                if(_queuedFlagFilter.Get1(j).QueueIndex == 1  && _atDeskFlagFilter.GetEntitiesCount() == 0)
                {
                    var travelerEntity = _queuedFlagFilter.GetEntity(j);
                    travelerEntity.Del<QueuedFlag>();
                    travelerEntity.Get<AtDeskFlag>();
                    EcsWorld.NewEntity().Get<MoveToPointEvent>() = new MoveToPointEvent
                    {
                        Point = SceneData.TravelersStayPointOne.position,
                        Character = travelerEntity
                    };
                }
                else
                {
                    var travelerEntity = _queuedFlagFilter.GetEntity(j);
                    travelerEntity.Get<QueuedFlag>().QueueIndex--;
                }
            }
        }

        foreach (var i in _awayTravelerEventFilter)
        {
            foreach (var j in _atDeskFlagFilter)
            {
                var travelerEntity = _atDeskFlagFilter.GetEntity(j);
                travelerEntity.Del<AtDeskFlag>();
                //бля бля бля, тут нужно добавить последствия для путника в зависимости от вердикта через case
                //switch (_awayTravelerEventFilter.Get1(i).Verdict)
                //{
                //    case Verdict.Admit:
                //        // Handle guilty verdict consequences
                //        break;
                //    case Verdict.TurnAway:
                //        // Handle innocent verdict consequences
                //        break;
                //    case Verdict.Quarantine:
                //        // Handle quarantine verdict consequences
                //        break;
                //    case Verdict.Burn:
                //        // Handle burn verdict consequences
                //        break;
                //    default:
                //        // Handle other cases if necessary
                //        break;
                //Что-то такое но пока тут радио молчания пусть уходит просто
                travelerEntity.Get<JudgedFlag>();
                EcsWorld.NewEntity().Get<MoveToPointEvent>() = new MoveToPointEvent
                {
                    Point = SceneData.TravelersDespawPoint.position,
                    Character = travelerEntity
                };
            }
        }
    }
}
