using Microsoft.Extensions.Configuration;
using TimeZoneConverter;

namespace App01.CrossCutting.Helper;

public class DateHelper(
        IConfiguration configuration
    )
{
    private readonly IConfiguration _configuration = configuration;

    public DateTime GetDate()
    {
        string timeZone;
        timeZone = _configuration["AppSettings:TimeZone"]!;

        TimeZoneInfo cstZone = TZConvert.GetTimeZoneInfo(timeZone);
        DateTime cstTime = TimeZoneInfo.ConvertTime(DateTime.UtcNow, cstZone);
        return cstTime;
    }
}
