using UnityEngine;
using Leopotam.Ecs;

/// <summary>
/// Состояние рантайма (настройки, прогресс между забегами).
/// Создаётся в EcsInclude и инжектится — не статика и не SO.
/// </summary>
public class RealtimeData
{
    public EcsEntity RaceEntity;

    //Race params

    public int CurrentDay;
    public DayPhase DayPhase;
    public ScreenId ScreenId;
    public GameOverReason GameOverReason;

    //World params
    public Season Season;
    public Weather Weather;
    public DayLight DayLight;
    public RatLevel RatLevel;

    //Camera
    public int WindowIndex;
}
