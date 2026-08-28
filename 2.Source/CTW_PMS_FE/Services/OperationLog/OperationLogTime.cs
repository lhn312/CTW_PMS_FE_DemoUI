using CTW_PMS_FE.Models.Shift;

namespace CTW_PMS_FE.Services.OperationLog;

/// <summary>
/// Helper dùng chung cho Nhật ký vận hành.
///
/// Quy tắc:
/// <list type="bullet">
///   <item><b>RecordTime</b> = mốc giờ nghiệp vụ, LUÔN về đầu giờ (mm=ss=0).
///     04:10 / 04:18 / 04:59 đều thuộc mốc 04:00.
///     <see cref="NormalizeRecordTime(DateTime)"/> chuẩn hóa 1 timestamp về RecordTime.</item>
///   <item><b>Audit timestamps</b> (RecordedAt, ScadaReadAt, UpdatedAt, ...) — giữ nguyên
///     phút/giây thực tế, KHÔNG truncate.</item>
/// </list>
/// </summary>
public static class OperationLogTime
{
    /// <summary>Chuẩn hóa DateTime về đầu giờ (mm=ss=0). 04:18 → 04:00.</summary>
    public static DateTime NormalizeRecordTime(DateTime time)
        => new(time.Year, time.Month, time.Day, time.Hour, 0, 0);

    /// <summary>Chuẩn hóa TimeOnly về đầu giờ. 04:18 → 04:00.</summary>
    public static TimeOnly NormalizeRecordTime(TimeOnly time)
        => new(time.Hour, 0);

    /// <summary>
    /// Sinh danh sách mốc RecordTime (on-the-hour) cho ca.
    /// Ca 1 (06-14): 06:00, 07:00, 08:00, 09:00, 10:00, 11:00, 12:00, 13:00, 14:00.
    /// Ca 2 (14-22): 14:00 ... 22:00.
    /// Ca 3 (22-06 next day): 22:00, 23:00, 00:00 ... 06:00.
    /// </summary>
    public static IReadOnlyList<DateTime> BuildShiftMilestones(ShiftModel shift, DateOnly date)
    {
        var start = date.ToDateTime(shift.StartTime);
        var end = shift.EndTime <= shift.StartTime
            ? date.AddDays(1).ToDateTime(shift.EndTime)
            : date.ToDateTime(shift.EndTime);

        var hours = (int)Math.Round((end - start).TotalHours);
        if (hours <= 0) return new[] { NormalizeRecordTime(start) };

        var result = new List<DateTime>(hours + 1);
        for (var i = 0; i <= hours; i++)
            result.Add(NormalizeRecordTime(start.AddHours(i)));
        return result;
    }
}
