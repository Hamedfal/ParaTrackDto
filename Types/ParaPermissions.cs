namespace ParaTrackDto.Types;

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
    /// 0x0, 0x, 0x, 0x0004
    /// </summary>
    RECURRENT_PATTERN_CREATE = 0x0000000000000004,

    /// <summary>
    /// 0x0, 0x, 0x, 0x0008
    /// </summary>
    AUDITLOGS_VIEW = 0x0000000000000008,

    /// <summary>
    /// 0x, 0x0200, 0x, 0x
    /// </summary>
    INCIDENT = 0x0000020000000000,

    /// <summary>
    /// 0x, 0x0400, 0x, 0x
    /// </summary>
    INCIDENT_UPDATE = 0x0000040000000000,

    /// <summary>
    /// 0x, 0x0800, 0x, 0x
    /// </summary>
    INCIDENT_DELETE = 0x0000080000000000,

    /// <summary>
    /// 0x, 0x1000, 0x, 0x
    /// </summary>
    PATROLACTION = 0x0000100000000000,

    /// <summary>
    /// 0x, 0x2000, 0x, 0x
    /// </summary>
    PATROLACTION_UPDATE = 0x0000200000000000,

    /// <summary>
    /// 0x, 0x4000, 0x, 0x
    /// </summary>
    PATROLACTION_DELETE = 0x0000400000000000,

    /// <summary>
    /// 0x, 0x8000, 0x, 0x
    /// </summary>
    KEYAUDIT_CREATE = 0x0000800000000000,

    /// <summary>
    /// 0x0001, 0x, 0x, 0x
    /// </summary>
    KEYAUDIT_UPDATE = 0x0001000000000000,

    /// <summary>
    /// 0x0002, 0x, 0x, 0x
    /// </summary>
    KEYAUDIT_DELETE = 0x0002000000000000,

    /// <summary>
    /// 0x0004, 0x, 0x, 0x
    /// </summary>
    PATROL_CREATE = 0x0004000000000000,

    /// <summary>
    /// 0x0008, 0x, 0x, 0x
    /// </summary>
    PATROL_UPDATE = 0x0008000000000000,

    /// <summary>
    /// 0x0010, 0x, 0x, 0x
    /// </summary>
    PATROL_DELETE = 0x0010000000000000,

    /// <summary>
    /// 0x0020, 0x, 0x, 0x
    /// </summary>
    PROPERTYDATA_CREATE = 0x0020000000000000,

    /// <summary>
    /// 0x0040, 0x, 0x, 0x
    /// </summary>
    PROPERTYDATA_UPDATE = 0x0040000000000000,

    /// <summary>
    /// 0x0080, 0x, 0x, 0x
    /// </summary>
    PROPERTYDATA_DELETE = 0x0080000000000000,

    /// <summary>
    /// 0x0100, 0x, 0x, 0x
    /// </summary>
    PROPERTY_CREATE = 0x0100000000000000,

    /// <summary>
    /// 0x0200, 0x, 0x, 0x
    /// </summary>
    PROPERTY_UPDATE = 0x0200000000000000,

    /// <summary>
    /// 0x0400, 0x, 0x, 0x
    /// </summary>
    PROPERTY_DELETE = 0x0400000000000000,

    /// <summary>
    /// 0x0800, 0x, 0x, 0x
    /// </summary>
    MANAGEMENTCOMPANY_CREATE = 0x0800000000000000,

    /// <summary>
    /// 0x1000 0000 0000 0000
    /// </summary>
    MANAGEMENTCOMPANY_UPDATE = 0x1000000000000000,

    /// <summary>
    /// 0x2000, 0x, 0x, 0x
    /// </summary>
    MANAGEMENTCOMPANY_DELETE = 0x2000000000000000
        ,
    /// <summary>
    /// 0x4000, 0x, 0x, 0x
    /// </summary>
    SUPERUSER = 0x4000000000000000
}


