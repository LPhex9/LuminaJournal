using LuminaJournal.Models;

namespace LuminaJournal.Services;

public class InsightsService
{
    public InsightData Compute(List<JournalEntry> entries)
    {
        if (entries.Count == 0) return new InsightData();

        var avgMood = (float)entries.Average(e => e.Mood);
        var avgEnergy = (float)entries.Average(e => e.Energy);
        var streak = ComputeStreak(entries);

        var last7Dates = Enumerable.Range(0, 7)
            .Select(i => DateTime.Today.AddDays(-6 + i))
            .ToList();

        // Support multiple entries per day by averaging them for the charts
        var byDate = entries.GroupBy(e => e.Date)
            .ToDictionary(g => g.Key, g => new {
                Mood = (int)Math.Round(g.Average(e => e.Mood)),
                Energy = (int)Math.Round(g.Average(e => e.Energy))
            });

        var moodTrend = last7Dates
            .Where(d => byDate.ContainsKey(d.ToString("yyyy-MM-dd")))
            .Select(d => {
                var key = d.ToString("yyyy-MM-dd");
                return new ChartPoint(d.ToString("ddd"), byDate[key].Mood);
            }).ToList();

        var energyTrend = last7Dates
            .Where(d => byDate.ContainsKey(d.ToString("yyyy-MM-dd")))
            .Select(d => {
                var key = d.ToString("yyyy-MM-dd");
                return new ChartPoint(d.ToString("ddd"), byDate[key].Energy);
            }).ToList();

        var dist = entries.GroupBy(e => e.Mood)
            .Select(g => new MoodCount(g.Key, g.Count(), GetEmoji(g.Key), GetLabel(g.Key)))
            .OrderByDescending(m => m.Mood)
            .ToList();

        var tags = entries.SelectMany(e => e.TagList)
            .GroupBy(t => t)
            .Select(g => new TagCount(g.Key, g.Count()))
            .OrderByDescending(t => t.Count)
            .Take(5)
            .ToList();

        return new InsightData
        {
            AverageMood = avgMood,
            AverageEnergy = avgEnergy,
            Streak = streak,
            TotalEntries = entries.Count,
            MoodTrend = moodTrend,
            EnergyTrend = energyTrend,
            MoodDistribution = dist,
            TopTags = tags,
            Recommendations = GenerateRecommendations(avgMood, avgEnergy, streak)
        };
    }

    private int ComputeStreak(List<JournalEntry> entries)
    {
        var dates = entries.Select(e => e.Date).Distinct().ToHashSet();
        int streak = 0;
        var curr = DateTime.Today;

        while (dates.Contains(curr.ToString("yyyy-MM-dd")))
        {
            streak++;
            curr = curr.AddDays(-1);
        }
        return streak;
    }

    private string GetEmoji(int mood) => mood switch { 1 => "😢", 2 => "😕", 3 => "😐", 4 => "😊", _ => "😄" };
    private string GetLabel(int mood) => mood switch { 1 => "Awful", 2 => "Bad", 3 => "Okay", 4 => "Good", _ => "Great" };

    private List<Recommendation> GenerateRecommendations(float avgMood, float avgEnergy, int streak)
    {
        var recs = new List<Recommendation>();
        if (avgMood < 3.0f)
            recs.Add(new Recommendation { Emoji = "🌿", Title = "Prioritize self-care", Body = "Your mood has been low. Try a short walk." });

        if (streak >= 7)
            recs.Add(new Recommendation { Emoji = "🔥", Title = $"{streak}-day streak!", Body = "You're doing great. Keep it up!" });

        return recs;
    }
}