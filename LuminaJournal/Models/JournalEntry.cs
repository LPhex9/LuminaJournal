using SQLite;

namespace LuminaJournal.Models;

[Table("journal_entries")]
public class JournalEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>ISO date "yyyy-MM-dd" — no longer unique, multiple entries per day allowed</summary>
    public string Date { get; set; } = "";

    /// <summary>Unix ms timestamp — used for ordering and streak calculation</summary>
    public long Timestamp { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    public string Note      { get; set; } = "";
    public int    Mood      { get; set; } = 3;
    public int    Energy    { get; set; } = 3;
    public string Gratitude { get; set; } = "";
    public string Tags      { get; set; } = "";

    // ── Computed helpers (not stored) ─────────────────────────────────────────

    [Ignore] public string MoodEmoji => Mood switch
    {
        1 => "😢", 2 => "😕", 3 => "😐", 4 => "😊", _ => "😄"
    };

    [Ignore] public string MoodLabel => Mood switch
    {
        1 => "Awful", 2 => "Bad", 3 => "Okay", 4 => "Good", _ => "Great"
    };

    [Ignore] public string EnergyLabel => Energy switch
    {
        1 => "Drained", 2 => "Low", 3 => "Neutral", 4 => "Energized", _ => "Charged"
    };

    [Ignore]
    public List<string> TagList =>
        string.IsNullOrWhiteSpace(Tags)
            ? new List<string>()
            : Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                  .ToList();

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
    public string DisplayTime
    {
        get
        {
            var dt = DateTimeOffset.FromUnixTimeMilliseconds(Timestamp).LocalDateTime;
            return dt.ToString("HH:mm");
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
