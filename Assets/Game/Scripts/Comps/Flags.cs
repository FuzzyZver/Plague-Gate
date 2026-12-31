// ═══ FLAG ═══ пустые метки: кто это и в каком он состоянии.
// Флаг — когда системе нужно ОТФИЛЬТРОВАТЬ сущности (EcsFilter<..., XFlag>).
// Взаимоисключающие состояния одной вещи (погода, свет, фаза) — enum в Attribute.

// ─────────── кто это ───────────
public struct RunFlag { }           // единственная сущность забега: день, город, бюджет, мир
public struct DoctorFlag { }        // игрок: здоровье, травы в маске, снаряжение
public struct TravelerFlag { }
public struct FindingFlag { }       // находка из журнала: что игрок увидел и где
public struct ToolFlag { }          // инструмент на столе
public struct RatFlag { }           // каждая крыса на столе — своя сущность
public struct CatFlag { }

// ─────────── путник: очередь ───────────
public struct QueuedFlag 
{
    public int QueueIndex;          // индекс в очереди (0 — первый, 1 — второй, ...)
}
public struct AtDeskFlag { }        // сейчас у стола — всегда ровно один
public struct JudgedFlag { }        // вердикт вынесен, последствия ждут ночи

// ─────────── путник: происхождение ───────────
public struct ReturningFlag { }     // уже приходил раньше
public struct ScriptedFlag { }      // заготовка события: инквизитор, телега с телами

// ─────────── путник: осмотр ───────────
public struct HoodOffFlag { }
public struct SleeveUpFlag { }
public struct BribeOnTableFlag { }

// ─────────── движение ───────────
public struct MoveFlag { }

// ─────────── стол ───────────
public struct ActiveToolFlag { }    // инструмент в руке

// ─────────── доктор ───────────
public struct DoctorInfectedFlag { }

// ─────────── забег ───────────
public struct PhaseLockFlag { }     // фазу нельзя двигать, пока игрок не разобрался
public struct GateClosedFlag { }    // прозвонил вечерний колокол
public struct RunOverFlag { }
public struct InspectionModeFlag { } //включен режим проверки
