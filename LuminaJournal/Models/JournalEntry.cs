using SQLite;

namespace LuminaJournal.Models;

[Table("journal_entries")]
public class JournalEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>ISO date string "yyyy-MM-dd"</summary>
    public string Date { get; set; } = "";

    /// <summary>Unix ms timestamp</summary>
    public long Timestamp { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    /// <summary>Free-form journal note</summary>
    public string Note { get; set; } = "";

    /// <summary>1 = Awful … 5 = Great</summary>
    public int Mood { get; set; } = 3;

    /// <summary>1 = Drained … 5 = Charged</summary>
    public int Energy { get; set; } = 3;

    /// <summary>One thing to be grateful for</summary>
    public string Gratitude { get; set; } = "";

    /// <summary>Comma-separated tags e.g. "work,health"</summary>
    public string Tags { get; set; } = "";

    // ── Computed helpers ──────────────────────────────────────────────────────

    [Ignore] public string MoodEmoji => Mood switch { 1 => "😢", 2 => "😕", 3 => "😐", 4 => "😊", _ => "😄" };
    [Ignore] public string MoodLabel => Mood switch { 1 => "Awful", 2 => "Bad", 3 => "Okay", 4 => "Good", _ => "Great" };
    [Ignore] public string EnergyLabel => Energy switch { 1 => "Drained", 2 => "Low", 3 => "Neutral", 4 => "Energized", _ => "Charged" };

    [Ignore]
    public List<string> TagList =>
        string.IsNullOrWhiteSpace(Tags)
            ? new List<string>()
            : Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    [Ignore]
    public string DisplayDate
    {
        get
        {
            if (DateTime.TryParse(Date, out var d))
                return d.ToString("dddd, d MMM");
            return Date;
        }
    }

    [Ignore]
    public string MonthYear
    {
        get
        {
            if (DateTime.TryParse(Date, out var d))
                return d.ToString("MMMM yyyy");
            return "";
        }
    }
}
