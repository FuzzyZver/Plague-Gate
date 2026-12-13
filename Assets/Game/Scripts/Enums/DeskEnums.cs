// ═══ СТОЛ ═══ инструменты и вердикты

public enum DeskTool
{
    Cane,
    Tongs,
    Lens,
    Lantern,
    WaxImprint,
    Hourglass,      // пульс
    Matula,         // уроскопия
    VinegarBowl,
    CoinScales,
    HeraldryRegistry,
    DistrictBook,
    Journal,
    Treatise
}

public enum Verdict
{
    None,
    Admit,
    TurnAway,
    Quarantine,
    Burn
}

public enum MistakeType
{
    None,
    AdmittedSick,
    AdmittedCriminal,
    AdmittedForger,
    AdmittedBanned,     // нарушил указ дня
    TurnedAwayHonest,
    QuarantinedHealthy,
    BurnedInnocent,     // гнев толпы
    BurnedCurable       // ранняя стадия — надо было в карантин
}
