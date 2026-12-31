// ═══ ДОКУМЕНТЫ ═══ ключи словарей и виды подделок

public enum DocumentType
{
    None,               //Нету документа
    TravelPass,         // подорожная грамота с печатью
    BirthRecord,        // выписка из церковной книги
    HealthCertificate   // справка о здоровье (fede di sanità)
}

/// <summary>Ключ поля. Одни и те же ключи у правды и у всех документов —
/// поэтому сверка сводится к сравнению значений по ключу.</summary>
public enum DocField
{
    FirstName,
    LastName,
    Gender,
    BirthYear,
    Occupation,
    District,
    Settlement,
    Parish,
    Purpose,            // цель прихода
    IssuedBy,
    IssueDate,
    ValidUntil,
    Seal = 12,
    CoatOfArms = 13
}

public enum ForgeryType
{
    None = 0,
    ErasedText = 1,
    NameMismatch = 2,
    // Preserve serialized values. The retired house and heraldry rules used 3–8.
    WrongDistrict = 9,
    Expired = 10,
    MissingDocument = 11,
    ForeignArms = 12,
    CounterfeitArms = 13,
    ForeignSeal = 14,
    CounterfeitSeal = 15,
    OldSealOnNewParchment = 16,
    DamagedSeal = 17
}
