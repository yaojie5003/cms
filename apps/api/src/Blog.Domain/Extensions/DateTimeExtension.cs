using System.Globalization;

namespace System;

/// <summary>
/// 时间戳扩展
/// </summary>
public static class DateTimeExtension
{
    /// <summary>
    /// DateTime类型的时间转换成long类型的时间(13位时间戳)
    /// </summary>
    /// <param name="dateTime">DateTime类型的时间</param>
    /// <returns>13位long类型的时间戳,精确到毫秒级</returns>
    public static long ToUTCMillisecond(this DateTime dateTime)
    {
        return (dateTime.ToUniversalTime().Ticks - 621355968000000000) / 10_000;
    }
    /// <summary>
    /// DateTime类型的时间转换成int类型的时间(10位时间戳)
    /// </summary>
    /// <param name="dateTime">DateTime类型的时间</param>
    /// <returns>10位int类型的时间戳,精确到秒级</returns>
    public static int ToUTCSecond(this DateTime dateTime)
    {
        return (int)((dateTime.ToUniversalTime().Ticks - 621355968000000000) / 10_000_000);
    }
    /// <summary>
    /// 13位的时间戳转换成DateTime类型的时间
    /// </summary>
    /// <param name="time">13位的时间戳</param>
    /// <returns>DateTime类型的时间</returns>
    public static DateTime UTCMillisecondToDateTime(this long time)
    {
        DateTime unixTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return unixTime.AddMilliseconds(time).ToLocalTime();
    }
    /// <summary>
    /// 10位的时间戳转换成DateTime类型的时间
    /// </summary>
    /// <param name="time">10位的时间戳</param>
    /// <returns>DateTime类型的时间</returns>
    public static DateTime UTCSecondToDateTime(this int time)
    {
        DateTime unixTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return unixTime.AddSeconds(time).ToLocalTime();
    }


    /// 如果转换失败，返回 null。
    /// </summary>
    /// <param name="dateTimeString">要转换的日期时间字符串。</param>
    /// <param name="format">日期的格式，默认为 "yyyy-MM-dd HH:mm:ss"。</param>
    /// <returns>转换成功则返回 long? 类型的时间戳，否则返回 null。</returns>
    public static long ToUTCMillisecondOrDefault(this string dateTimeString, string format = "yyyy-MM-dd HH:mm:ss")
    {
        if (DateTime.TryParseExact(
            dateTimeString,
            format,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime dateTime
            ))
        {
            return dateTime.ToUTCMillisecond(); // 复用已有的扩展方法
        }
        return 0; // 转换失败
    }

}