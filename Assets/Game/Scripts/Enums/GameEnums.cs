// ═══ ИГРА ═══ цикл дня, экраны, конец забега

public enum DayPhase
{
    Morning,    // глашатай, указы и слухи
    Gate,       // очередь у ворот
    Night       // город переваривает день, итоги, улучшения
}

public enum ScreenId
{
    None,
    MorningBrief,
    Desk,
    NightSummary,
    Upgrades,
    GameOver
}

public enum GameOverReason
{
    None,
    CityFell,       // Заражение на максимуме
    DoctorBurned,   // Порядок на нуле — толпа сожгла тебя
    DoctorDied,     // сам заразился и не вылечился
    Dismissed,      // долги и штрафы
    Survived        // дожил до конца кампании
}
