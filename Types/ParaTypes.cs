namespace ParaTrackDto.Types;

public enum RecurrenceType
{
    Hourly,
    Daily,
    Weekly,
    Monthly,
    Yearly
}

[Flags]
public enum RecurrenceDayFlags
{
    None = 0,
    Sunday = 1,
    Monday = 2,
    Tuesday = 4,
    Wednesday = 8,
    Thursday = 16,
    Friday = 32,
    Saturday = 64
}

public enum RecurrenceTimePatternMode
{
    SpecificTimes = 0,
    EveryNHours = 1
}

public enum RecurrenceMonthlyPatternMode
{
    DayOfMonth = 0,
    NthWeekday = 1,
    MinimumDaysApart = 2
}

public enum RecurrenceYearlyPatternMode
{
    DayOfMonth = 0,
    NthWeekday = 1
}

public enum RecurrenceOrdinal
{
    First = 1,
    Second = 2,
    Third = 3,
    Fourth = 4,
    Last = 5
}

public enum PatrolStatus
{
    NONE = 0,

    AWAITING,

    INPROGRESS,

    COMPLETED,

    MISSED
}

public enum IncidentPriority
{
    LOW = 0,

    REGULAR,

    HIGH
}

public enum IncidentStatus
{
    OPEN = 0,
    INPROGRESS,
    ONHOLD,
    CLOSED
}

public enum KeyType
{
    KEY = 0,
    FOB = 1
}
