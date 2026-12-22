namespace DbAccess.Implementation;

internal sealed class DatabaseOptions
{
    public const string SectionName = "ConnectionStrings";
    public string DocflowConnection { get; set; } = string.Empty;
    public string? PostgresVersion { get; set; }
}
