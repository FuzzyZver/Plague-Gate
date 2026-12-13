// ═══ МИР ═══ сезон, погода, свет, город

public enum Season
{
    Spring,
    Summer,     // пик бубонной чумы
    Autumn,
    Winter      // лёгочная форма, все в капюшонах
}

public enum Weather
{
    Clear,
    Overcast,
    Rain,       // глушит запахи
    Fog,
    Snow,
    Heat        // вонь, мухи
}

public enum DayLight
{
    Dawn,
    Morning,
    Noon,
    Afternoon,
    Dusk        // лупа и косой свет хуже без фонаря; потом колокол
}

public enum CityStat
{
    Population,
    Food,
    Order,      // низкий → недовольство, в пределе сожгут доктора
    Infection   // максимум → город пал
}

public enum RatLevel
{
    None,
    Few,
    Many,
    Swarm
}
