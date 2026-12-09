using UnityEngine;
using Leopotam.Ecs;

public class InitSystem : Injects, IEcsPreInitSystem
{
    public void PreInit()
    {
        // Здесь Actor-ы из SceneData получают свои сущности: actor.Init(EcsWorld);
    }
}
