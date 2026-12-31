using UnityEngine;

[CreateAssetMenu(fileName = "TravelersConfig", menuName = "Configs/TravelersConfig")]
public class TravelersConfig : ScriptableObject
{
    // ─────────────────────────────  ПУЛЫ ИМЁН  ─────────────────────────────

    public string[] MaleNames =
    {
        "Толфхаф", "Пингалура", "Щелрик", "Химрэш", "Милогульф",
        "Хорзфёрт", "Нарофаст", "Флюджрик", "Звёклимсь", "Клётсил",
        "Мельскъел", "Трегрём", "Вердрют", "Клеймфёрт", "Глероаль",
        "Луридафль", "Флёшскъель", "Альсъель", "Анрель", "Фелсхель",
        "Фарвинд", "Миронгард"
    };

    public string[] FemaleNames =
    {
        "Пингофура", "Щелрила", "Атритска", "Хлорнишна", "Карьина",
        "Либскъела", "Флюшкёнра", "Милонгульфа", "Лужнерта", "Глероаль",
        "Въелкаль"
    };

    public string[] MaleEpithets =
    {
        "Фролл", "Сквёрн", "Хлурн", "Грэнц", "Сритш", "Глокк",
        "Крёгш", "Звёкл", "Наробст", "Шильнард", "Трамсёльк", "Либскъел"
    };

    public string[] FemaleEpithets =
    {
        "Фролла", "Сквёрна", "Хлурна", "Грэнца", "Сритша", "Глокка",
        "Крёгша", "Звёкла", "Наробста", "Шильнарда", "Трамсёлька", "Либскъела"
    };

    public OccupationEntry[] OccupationEntry =
    {
        new OccupationEntry { Occupation = Occupation.Peasant, MaleTitle = "Крестьянин", FemaleTitle = "Крестьянка" },
        new OccupationEntry { Occupation = Occupation.Craftsman, MaleTitle = "Ремесленник", FemaleTitle = "Ремесленница" },
        new OccupationEntry { Occupation = Occupation.Merchant, MaleTitle = "Торговец", FemaleTitle = "Торговка" },
        new OccupationEntry { Occupation = Occupation.Monk, MaleTitle = "Монах", FemaleTitle = "Монахиня" },
        new OccupationEntry { Occupation = Occupation.Priest, MaleTitle = "Служитель Пяти", FemaleTitle = "Служительница Пяти" },
        new OccupationEntry { Occupation = Occupation.Pilgrim, MaleTitle = "Паломник", FemaleTitle = "Паломница" },
        new OccupationEntry { Occupation = Occupation.Soldier, MaleTitle = "Солдат", FemaleTitle = "Маркитантка" },
        new OccupationEntry { Occupation = Occupation.Noble, MaleTitle = "Помещик", FemaleTitle = "Помещица" },
        new OccupationEntry { Occupation = Occupation.Refugee, MaleTitle = "Беженец", FemaleTitle = "Беженка" },
        new OccupationEntry { Occupation = Occupation.Minstrel, MaleTitle = "Менестрель", FemaleTitle = "Сказительница" },
        new OccupationEntry { Occupation = Occupation.Beggar, MaleTitle = "Нищий", FemaleTitle = "Нищая" }
    };

    //public string[] Secret = { }; под секреты я думаю надо будет сделать отдельный массив с отиветами людей и конфиг отдельный для диалогов
    //public string[] InterrogationTopic = { }; тут тоже самое

    public DistrictEntry[] Districts =
    {
        new DistrictEntry { District = "Захолмовье", CrestId = CrestId.Zakholmovye, Settlements = new[] { "Фир" } },
        new DistrictEntry { District = "Лихолесье", CrestId = CrestId.Likholesye, Settlements = new[] { "Переправск", "Фолан", "Далбур", "Трейт", "Милораль", "Злиефвинг" } },
        new DistrictEntry { District = "Сулапхолфаст", CrestId = CrestId.Sulapkholfast, Settlements = new[] { "Иохегэнд", "Елоувел" } },
        new DistrictEntry { District = "Азлеалфаст", CrestId = CrestId.Azlealfast, Settlements = new[] { "Тазласо", "Клаоувэйр", "Рате" } },
        new DistrictEntry { District = "Брансе", CrestId = CrestId.Branse, Settlements = new[] { "Аумауфиа", "Влиавэнси", "Клард", "Аджадена", "Клеазертон", "Сонфорл" } },
        new DistrictEntry { District = "Теплофенд", CrestId = CrestId.Teplofend, Settlements = new[] { "Теплофенд", "Теплый бергер", "Фоукфенд" } },
        new DistrictEntry { District = "Аплауфаст-Аеброрвер", CrestId = CrestId.AplaufastAebrorver, Settlements = new[] { "Аистиакстол", "Дреоурора" } },
        new DistrictEntry { District = "Бовер", CrestId = CrestId.Bover, Settlements = new[] { "Беит", "Блилзэнс" } },
        new DistrictEntry { District = "Аетриамор", CrestId = CrestId.Aetriamor, Settlements = new[] { "Блавайн" } },
        new DistrictEntry { District = "Апецестер", CrestId = CrestId.Apetsester, Settlements = new[] { "Стровер", "Дривиль", "Глаплард", "Аутевайн", "Епреоган" } },
        new DistrictEntry { District = "Треим", CrestId = CrestId.Treim, Settlements = new[] { "Меадрате", "Хеахоре" } },
        new DistrictEntry { District = "Глеим", CrestId = CrestId.Gleim, Settlements = new[] { "Налхоре", "Кровер" } },
        new DistrictEntry { District = "Фледо", CrestId = CrestId.Fledo, Settlements = new[] { "Ацовер", "Фреувер", "Велей", "Флаевайн", "Шул", "Чеслех", "Авоепелес" } },
        new DistrictEntry { District = "Атрисмонт", CrestId = CrestId.Atrismont, Settlements = new[] { "Дертоувер", "Шебёрн", "Циелвер", "Ивлимбёрн", "Чехлф" } },
        new DistrictEntry { District = "Плеапориае", CrestId = CrestId.Pleaporiae, Settlements = new[] { "Злоувер", "Блаофдейл", "Брантбёрн", "Акеодхам", "Оикрусбёрн" } },
        new DistrictEntry { District = "Блориа", CrestId = CrestId.Bloria, Settlements = new[] { "Ашубёрн", "Нэлп", "Жех", "Ивлордейл" } },
        new DistrictEntry { District = "Ксанд", CrestId = CrestId.Ksand, Settlements = new[] { "Великий Переход" } }
    };

    public int MinAge = 14;
    public int MaxAge = 70;

    public TravelerActor TravelerPrefab;
    public int TravelersPerDay = 5;
    public float SecretChance = 0.15f;
    public float BodyMarkChance = 0.1f;

    [Header("Movement")]
    public float WalkSpeed = 2f;
    public float ArriveDistance = 0.01f;


}

[System.Serializable]
public struct OccupationEntry
{
    public Occupation Occupation;
    public string MaleTitle;
    public string FemaleTitle;
}

[System.Serializable]
public struct DistrictEntry
{
    public string District;
    public CrestId CrestId;
    public string[] Settlements;
}
