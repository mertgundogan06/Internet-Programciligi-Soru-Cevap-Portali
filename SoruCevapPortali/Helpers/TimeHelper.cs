namespace SoruCevapPortali.Helpers
{
    // "3 saat önce", "2 gün önce" gibi metinler üretir (View'larda kullanılır).
    public static class TimeHelper
    {
        public static string TimeAgo(this DateTime date)
        {
            var span = DateTime.Now - date;
            if (span.TotalMinutes < 1) return "az önce";
            if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} dakika önce";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours} saat önce";
            if (span.TotalDays < 30) return $"{(int)span.TotalDays} gün önce";
            return date.ToString("dd.MM.yyyy");
        }

        public static string Initials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "?";
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1) return parts[0].Substring(0, 1).ToUpper();
            return (parts[0].Substring(0, 1) + parts[^1].Substring(0, 1)).ToUpper();
        }
    }
}
