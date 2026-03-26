namespace LuminaJournal.Models;

public class InsightData
{
    public float  AverageMood       { get; set; }
    public float  AverageEnergy     { get; set; }
    public int    Streak            { get; set; }
    public int    TotalEntries      { get; set; }
    public bool   HasEnoughData     => TotalEntries >= 3;

    public List<ChartPoint>    MoodTrend           { get; set; } = new();
    public List<ChartPoint>    EnergyTrend         { get; set; } = new();
    public List<MoodCount>     MoodDistribution    { get; set; } = new();
    public List<TagCount>      TopTags             { get; set; } = new();
    public List<Recommendation> Recommendations    { get; set; } = new();
}

public record ChartPoint(string Label, int Value);
public record MoodCount(int Mood, int Count, string Emoji, string Label);
public record TagCount(string Tag, int Count);

public class Recommendation
{
    public string Emoji { get; set; } = "";
    public string Title { get; set; } = "";
    public string Body  { get; set; } = "";
}
