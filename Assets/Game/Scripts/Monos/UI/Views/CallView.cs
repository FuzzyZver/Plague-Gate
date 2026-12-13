using UnityEngine;
using Leopotam.Ecs;

public class CallView : MonoBehaviour
{
    private EcsWorld _world;

    public void Init(EcsWorld world)
    {
        _world = world;
    }

    public void OnClickNextTraveler()
    {
        _world.NewEntity().Get<NextTravelerEvent>();
    }

    public void OnClickAwayTraveler()
    {
        _world.NewEntity().Get<AwayTravelerEvent>();
    }
}
