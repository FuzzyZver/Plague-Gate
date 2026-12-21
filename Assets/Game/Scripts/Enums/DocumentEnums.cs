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
    SealHouse           // id дома в реестре гербов
}

public enum ForgeryType
{
    None,
    ErasedText,         // подчистка — видна под косым светом
    NameMismatch,       // имя расходится между документами
    UnknownHouse,       // герба нет в реестре
    RevokedHouse,       // печать отозвана
    WrongTincture,      // не тот цвет в гербе
    WrongCharge,        // не та фигура
    WrongDivision,      // не то деление щита
    FreshWax,           // свежий сургуч на старой грамоте
    WrongDistrict,      // деревня не из этого церковного округа
    Expired,
    MissingDocument
}
