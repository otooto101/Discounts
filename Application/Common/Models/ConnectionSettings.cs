namespace Application.Common.Models;

public class ConnectionSettings
{
    public const string SectionName = "ConnectionStrings";

    public string DiscountsDbConnection { get; init; } = string.Empty;
    public string Redis { get; init; } = string.Empty;
}