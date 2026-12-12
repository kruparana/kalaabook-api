namespace KalaaBook.Infrastructure.Auth;

public sealed class Msg91Options
{
    public const string SectionName = "Msg91";
    public string AuthKey { get; set; } = string.Empty;
    public string TemplateId { get; set; } = string.Empty;
    public string SenderId { get; set; } = "KALABK";
    public string BaseUrl { get; set; } = "https://control.msg91.com/api/v5/";
}
