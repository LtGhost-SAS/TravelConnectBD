namespace TravelConnectBD.Web.Helpers;

/// <summary>Bangla names for well-known destinations, shown next to the English name.</summary>
public static class PlaceNames
{
    private static readonly Dictionary<string, string> Bangla = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Cox's Bazar"] = "কক্সবাজার",
        ["Sajek Valley"] = "সাজেক ভ্যালি",
        ["Saint Martin's Island"] = "সেন্ট মার্টিন",
        ["Sundarbans"] = "সুন্দরবন",
        ["Bandarban"] = "বান্দরবান",
        ["Sreemangal"] = "শ্রীমঙ্গল",
        ["Sylhet"] = "সিলেট",
        ["Kuakata"] = "কুয়াকাটা",
        ["Rangamati"] = "রাঙ্গামাটি",
        ["Ratargul"] = "রাতারগুল",
        ["Jaflong"] = "জাফলং",
        ["Paharpur"] = "পাহাড়পুর"
    };

    public static string? InBangla(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        var key = name.Replace('’', '\'').Trim();
        return Bangla.TryGetValue(key, out var bn) ? bn : null;
    }
}
