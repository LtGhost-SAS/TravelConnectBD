namespace TravelConnectBD.Web.Helpers;

public static class MediaUrl
{
    public static string Combine(string apiBase, string? relative)
    {
        if (string.IsNullOrWhiteSpace(relative))
        {
            return string.Empty;
        }

        if (relative.StartsWith("http", StringComparison.OrdinalIgnoreCase))
        {
            return relative;
        }

        return $"{apiBase.TrimEnd('/')}/{relative.TrimStart('/')}";
    }

    public static int Hue(string? seed)
    {
        if (string.IsNullOrEmpty(seed))
        {
            return 152;
        }

        unchecked
        {
            var hash = 23;
            foreach (var c in seed)
            {
                hash = hash * 31 + c;
            }

            return Math.Abs(hash) % 360;
        }
    }
}
