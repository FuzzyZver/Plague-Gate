// ═══ ГЕРАЛЬДИКА ═══ герб собирается из частей — так подделки рождаются сами

public enum Tincture
{
    Or,         // золото
    Argent,     // серебро
    Gules,      // червлень
    Azure,      // лазурь
    Vert,       // зелень
    Sable,      // чернь
    Purpure     // пурпур
}

public enum FieldDivision
{
    Plain,
    PerPale,    // рассечённый
    PerFess,    // пересечённый
    PerBend,    // скошенный
    PerChevron, // стропильный
    Quarterly   // четверочастный
}

public enum Charge
{
    None,
    Lion,
    Eagle,
    Stag,
    Boar,
    Tower,
    Cross,
    Key,
    Sword,
    Rose,
    Lily,
    Wheel
}

public enum RegistryStatus
{
    Registered,
    Revoked,
    NotListed   // такого дома не существует
}
