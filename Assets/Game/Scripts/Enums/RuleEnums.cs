// ═══ УКАЗЫ ═══ утренний пергамент: правило = вид + условие + требуемый вердикт

public enum EdictKind
{
    Ban,                // «из Ольховки никого не пускать»
    Wanted,             // «ищем дезертира с клеймом на левом плече»
    SymptomOfDay,       // «симптом дня: жёлтые белки глаз»
    NewRequirement,     // «с сегодняшнего дня нужна справка о здоровье»
    Rumor               // без правила: подсказка или атмосфера
}

public enum EdictCondition
{
    FromVillage,
    FromDistrict,
    HasSymptom,
    HasMark,
    HouseRevoked,
    HasOccupation,
    MissingDocument
}
