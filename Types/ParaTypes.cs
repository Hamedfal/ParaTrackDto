namespace ParaTrackDto.Types;

[Flags]
public enum HolidayType
{
    ONTARIO = 1,
    FEDERAL = 2,
    CIVIC = 4,
    REMEMBRANCE = 8,
    EASTER_SUNDAY = 16,
    EASTER_MONDAY = 32,
    TRUTH_RECONCILIATION = 64,
}

public enum ScheduleType
{
    Hourly,
    Daily,
    Weekly,
    Monthly,
    Yearly
}

[Flags]
public enum ScheduleDayFlags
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

public enum ScheduleTimePatternMode
{
    SpecificTimes = 0,
    EveryNHours = 1
}

public enum ScheduleMonthlyPatternMode
{
    DayOfMonth = 0,
    NthWeekday = 1,
    MinimumDaysApart = 2
}

public enum ScheduleYearlyPatternMode
{
    DayOfMonth = 0,
    NthWeekday = 1
}

public enum ScheduleOrdinal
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

    MISSED,

    CANCELLED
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
    ONHOLD,
    CLOSED
}

public enum KeyType
{
    KEY = 0,
    FOB = 1
}

public enum MediaStorageType
{
    SharedFolder,

    SqlServer,

    DirectUrl,

    AzureStorage,

    AmazonS3
}
