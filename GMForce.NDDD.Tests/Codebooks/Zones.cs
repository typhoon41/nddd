namespace GMForce.NDDD.Tests.Codebooks;

internal static class Zones
{
    /// <summary>Central European time: UTC+1 in winter, UTC+2 in summer, switching on the last Sunday of March and October.</summary>
    public static TimeZoneInfo Belgrade => TimeZoneInfo.FindSystemTimeZoneById("Europe/Belgrade");
}
