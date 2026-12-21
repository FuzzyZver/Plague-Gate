using UnityEngine;

[CreateAssetMenu(fileName = "DocumentsConfig", menuName = "Configs/DocumentsConfig")]
public class DocumentsConfig : ScriptableObject
{
    public DocumentChance[] DocumentChance =
    {
        new DocumentChance
        {
            Type = DocumentType.TravelPass, HaveChance = 0.9f, ForgeryChance = 0.2f,
            Fields = new[] { DocField.FirstName, DocField.LastName, DocField.Gender, DocField.Occupation,
                             DocField.Settlement, DocField.Purpose, DocField.IssuedBy, DocField.IssueDate, DocField.ValidUntil }
        },
        new DocumentChance
        {
            Type = DocumentType.BirthRecord, HaveChance = 0.8f, ForgeryChance = 0.15f,
            Fields = new[] { DocField.FirstName, DocField.LastName, DocField.Gender, DocField.BirthYear,
                             DocField.Settlement, DocField.District, DocField.Parish, DocField.IssuedBy }
        },
        new DocumentChance
        {
            Type = DocumentType.HealthCertificate, HaveChance = 0.6f, ForgeryChance = 0.2f,
            Fields = new[] { DocField.FirstName, DocField.LastName, DocField.Settlement,
                             DocField.IssuedBy, DocField.IssueDate, DocField.ValidUntil }
        }
    };

    public ForgeryType[] AllowedForgeries = { ForgeryType.NameMismatch };
    [Header("Dates")]
    public int CurrentYear = 2412;
    public int TravelPassValidYearsMin = 1;
    public int TravelPassValidYearsMax = 3;
    public int HealthCertificateValidYears = 1;

    [Header("Field values")]
    public string MaleLabel = "Муж.";
    public string FemaleLabel = "Жен.";

    public string[] Purposes =
    {
        "Торговля на рынках столицы",
        "Поклонение собору Пяти",
        "Поиск заработка",
        "К родне в столице",
        "Служба Антрансфелю",
        "Бегство от голода",
        "Сплав товаров по Хао",
        "Учение в ремесленной гильдии",
        "Прошение ко Второму Собранию"
    };

    public string[] TravelPassIssuers =
    {
        "Совет города, {0}",
        "Канцелярия наместника, {0}",
        "Ратуша, {0}"
    };

    public string[] BirthRecordIssuers =
    {
        "Писарь прихода Пяти, {0}",
        "Настоятель часовни Пяти, {0}"
    };

    public string ParishFormat = "Приход Пяти, {0}";

    public string[] HealthCertificateIssuers =
    {
        "Лекарь-грудан, {0}",
        "Лекарская палата, {0}"
    };
}

[System.Serializable]
public struct DocumentChance
{
    public DocumentType Type;
    public DocField[] Fields;
    [Range(0, 1)] public float HaveChance; //Шанс имения документа у путника
    [Range(0, 1)] public float ForgeryChance; //Шанс подделки/ошиюки документа. В недалеком будущем вероятно надо сделать в зависимости от сложности чтобы было несколько ошибок в одном доке.
}