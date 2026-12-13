// ═══ МЕДИЦИНА ═══ болезни, симптомы, где и чем их искать

public enum Disease
{
    None,
    Plague,
    Dysentery,
    Leprosy,
    Smallpox,
    Ergotism    // Антонов огонь — НЕ заразен, ловушка для игрока
}

public enum DiseaseStage
{
    None,
    Early,
    Late,
    Recovered   // оспа: рябины, иммунен
}

/// <summary>Незаразные состояния, которые дают похожие симптомы — ложные срабатывания.</summary>
public enum Condition
{
    None,
    Hunger,         // впалые глаза, слабость
    Exhaustion,
    Drunkenness     // запах изо рта, шатается
}

/// <summary>Симптомы общие для всех болезней: на пересечениях держится дедукция.</summary>
public enum Symptom
{
    // чума
    RatBites,
    Bubo,
    BlackenedFingers,   // + Антонов огонь
    BlackenedNose,
    BlackenedEars,
    // обезвоживание (дизентерия)
    DryLips,
    SunkenEyes,         // + голод
    WrinkledFingers,
    Cramps,
    // проказа
    PaleNumbSpots,
    ThickenedFaceSkin,
    MissingFingers,
    HoarseVoice,
    // оспа
    PustularRash,
    Pockmarks,
    // Антонов огонь
    Convulsions,
    Delirium,
    // общие
    Fever,
    Cough,
    FoulBreath,
    YellowEyes,
    Weakness
}

public enum BodyZone
{
    Head,
    Face,
    Eyes,
    Mouth,
    Neck,
    Armpits,
    LeftShoulder,
    RightShoulder,
    Arms,
    Hands,
    Torso,
    Groin,
    Legs
}

/// <summary>Как симптом обнаруживается — от этого зависит, каким инструментом его искать.</summary>
public enum DetectionMethod
{
    Visible,
    UnderHood,
    UnderSleeve,
    UnderClothes,
    Smell,
    Pulse,
    Urine,
    Voice,
    Behaviour   // судороги, бред — видно в поведении и на допросе
}

public enum UrineColor
{
    Clear,
    Pale,
    Amber,
    Dark,       // жар
    Bloody,     // дизентерия
    Cloudy
}
