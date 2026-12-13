// ═══ ПУТНИК ═══ кто он, что скрывает, как реагирует

public enum Gender
{
    Male,
    Female
}

public enum Occupation
{
    Peasant,
    Craftsman,
    Merchant,
    Monk,
    Priest,
    Pilgrim,
    Soldier,
    Noble,
    Refugee,
    Minstrel,
    Beggar
}

public enum Secret
{
    None,
    Deserter,
    Criminal,
    Heretic,
    Spy,
    Smuggler
}

public enum BodyMark
{
    None,
    CriminalBrand,
    DeserterBrand,
    Scar
}

public enum InterrogationTopic
{
    Origin,
    Purpose,
    Name,
    Prayer,     // «Отче наш» — еретик или иноземец собьётся
    Mark,
    Symptom,
    Document,
    Bribe
}

public enum Reaction
{
    None,
    Cough,
    Flinch,
    Nervous,
    Plead,
    Angry,
    Faint,
    Convulse
}
