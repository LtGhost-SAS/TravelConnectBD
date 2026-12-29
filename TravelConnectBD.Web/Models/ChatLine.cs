namespace TravelConnectBD.Web.Models;

/// <summary>One chat message, shaped for the page and for the polling script.</summary>
public record ChatLine(int Id, int SenderId, string Sender, string Content, string Time, bool Mine)
{
    public static string FormatTime(DateTime sentAtUtc)
    {
        var local = DateTime.SpecifyKind(sentAtUtc, DateTimeKind.Utc).ToLocalTime();
        return local.Date == DateTime.Now.Date ? local.ToString("h:mm tt") : local.ToString("MMM d, h:mm tt");
    }
}
