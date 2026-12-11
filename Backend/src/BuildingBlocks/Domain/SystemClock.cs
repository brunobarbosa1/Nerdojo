namespace Service.Kanban.Study.BuildingBlocks.Domain;

/// The only source of "now" inside the domain. Tests can freeze time with Set and must call Reset.
public static class SystemClock
{
    private static DateTime? _customDate;

    public static DateTime Now => _customDate ?? DateTime.UtcNow;

    public static void Set(DateTime customDate)
    {
        _customDate = customDate.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(customDate, DateTimeKind.Utc)
            : customDate.ToUniversalTime();
    }

    public static void Reset()
    {
        _customDate = null;
    }
}
