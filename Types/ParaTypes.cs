namespace ParaTrackDto.Types
{
    /// <summary>
    /// 64 bits access permissions
    /// </summary>
    [Flags]
    public enum ParaPermissions : long
    {
        NONE = 0x0000000000000000,

        /// <summary>
        /// all users of ParaTrack must have this flag set
        /// </summary>
        REMOTE_USER = 0x0000000000000001,

        /// <summary>
        /// all users of PplParaTrack must have this flag set
        /// </summary>
        PARAGONIAN = 0x0000000000000002,

        /// <summary>
        /// 0x0100 0000 0000 0000
        /// </summary>
        PROPERTY_CREATE = 0x0100000000000000,

        /// <summary>
        /// 0x0200 0000 0000 0000
        /// </summary>
        PROPERTY_UPDATE = 0x0200000000000000,

        /// <summary>
        /// 0x0400 0000 0000 0000
        /// </summary>
        PROPERTY_DELETE = 0x0400000000000000,

        /// <summary>
        /// 0x0800 0000 0000 0000
        /// </summary>
        MANAGEMENTCOMPANY_CREATE = 0x0800000000000000,

        /// <summary>
        /// 0x1000 0000 0000 0000
        /// </summary>
        MANAGEMENTCOMPANY_UPDATE = 0x1000000000000000,

        /// <summary>
        /// 0x2000 0000 0000 0000
        /// </summary>
        MANAGEMENTCOMPANY_DELETE = 0x2000000000000000
            ,
        /// <summary>
        /// 0x4000, 0000, 0000, 0000
        /// </summary>
        SUPERUSER = 0x4000000000000000
    }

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
}
