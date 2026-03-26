using LuminaJournal.Models;

namespace LuminaJournal.Services;

public class InsightsService
{
    public InsightData Compute(List<JournalEntry> entries)
    {
        if (entries.Count == 0) return new InsightData();

        var avgMood   = (float)entries.Average(e => e.Mood);
        var avgEnergy = (float)entries.Average(e => e.Energy);
        var streak    = ComputeStreak(entries);

        // ── Mood / Energy trend (last 7 days with data) ──────────────────────
        var last7Dates = Enumerable.Range(0, 7)
            .Select(i => DateTime.Today.AddDays(-6 + i))
            .ToList();

        var byDate = entries.GroupBy(e => e.Date)
            .ToDictionary(g => g.Key, g => g.First());

        var moodTrend = last7Dates
            .Where(d => byDate.ContainsKey(d.ToString("yyyy-MM-dd")))
            .Select(d =>
            {
                var key = d.ToString("yyyy-MM-dd");
                return new ChartPoint(d.ToString("ddd"), byDate[key].Mood);
            })
            .ToList();

        var energyTrend = last7Dates
            .Where(d => byDate.ContainsKey(d.ToString("yyyy-MM-dd")))
            .Select(d =>
            {
                var key = d.ToString("yyyy-MM-dd");
                return new ChartPoint(d.ToString("ddd"), byDate[key].Energy);
            })
            .ToList();

        // ── Mood distribution ────────────────────────────────────────────────
        string[] emojis = { "😢", "😕", "😐", "😊", "😄" };
        string[] labels = { "Awful", "Bad", "Okay", "Good", "Great" };
        var dist = Enumerable.Range(1, 5)
            .Select(m => new MoodCount(m, entries.Count(e => e.Mood == m), emojis[m - 1], labels[m - 1]))
            .ToList();

        // ── Top tags ─────────────────────────────────────────────────────────
        var tagCounts = entries
            .SelectMany(e => e.TagList)
            .GroupBy(t => t)
            .Select(g => new TagCount(g.Key, g.Count()))
            .OrderByDescending(t => t.Count)
            .Take(5)
            .ToList();

        return new InsightData
        {
            AverageMood      = avgMood,
            AverageEnergy    = avgEnergy,
            Streak           = streak,
            TotalEntries     = entries.Count,
            MoodTrend        = moodTrend,
            EnergyTrend      = energyTrend,
            MoodDistribution = dist,
            TopTags          = tagCounts,
            Recommendations  = BuildRecommendations(avgMood, avgEnergy, entries, streak)
        };
    }

    private static int ComputeStreak(List<JournalEntry> entries)
    {
        var dates  = entries.Select(e => e.Date).ToHashSet();
        int streak = 0;
        var cursor = DateTime.Today;
        if (!dates.Contains(cursor.ToString("yyyy-MM-dd")))
            cursor = cursor.AddDays(-1);
        while (dates.Contains(cursor.ToString("yyyy-MM-dd")))
        {
            streak++;
            cursor = cursor.AddDays(-1);
        }
        return streak;
    }

    private static List<Recommendation> BuildRecommendations(
        float avgMood, float avgEnergy, List<JournalEntry> entries, int streak)
    {
        var recs = new List<Recommendation>();

        // Mood-based
        if (avgMood < 2.5f)
        {
            recs.Add(new Recommendation { Emoji = "💬", Title = "Reaching out helps",
                Body = "Your mood has been low lately. A conversation with someone you trust can shift things meaningfully." });
            recs.Add(new Recommendation { Emoji = "🙏", Title = "Gratitude resets perspective",
                Body = "Even on hard days, writing one small thing you appreciate can shift your emotional baseline." });
        }
        else if (avgMood < 3.5f)
        {
            recs.Add(new Recommendation { Emoji = "🎯", Title = "Small wins add up",
                Body = "Your mood is moderate. Set one small, achievable goal each day and celebrate completing it." });
        }
        else
        {
            recs.Add(new Recommendation { Emoji = "✨", Title = "Channel your good energy",
                Body = "You're in a strong emotional space! This is a great time to tackle something meaningful." });
        }

        // Energy-based
        if (avgEnergy < 2.5f)
            recs.Add(new Recommendation { Emoji = "🛌", Title = "Protect your energy",
                Body = "Low energy detected. Prioritise sleep quality, hydration, and a 10-minute walk outside." });
        else if (avgEnergy >= 4f)
            recs.Add(new Recommendation { Emoji = "⚡", Title = "Build in recovery",
                Body = "Your energy is high — great! Remember to schedule rest so you can sustain this long-term." });

        // Weekday pattern
        var wdMoods = entries.Where(e => DateTime.TryParse(e.Date, out var d) && (int)d.DayOfWeek is >= 1 and <= 5)
                             .Select(e => e.Mood).ToList();
        var weMoods = entries.Where(e => DateTime.TryParse(e.Date, out var d) && (int)d.DayOfWeek is 0 or 6)
                             .Select(e => e.Mood).ToList();
        if (wdMoods.Count >= 3 && weMoods.Count >= 2 && wdMoods.Average() < weMoods.Average() - 0.5)
            recs.Add(new Recommendation { Emoji = "📅", Title = "Weekday dip noticed",
                Body = "Your mood tends to drop on weekdays. Try adding one enjoyable thing into each workday." });

        // Streak
        if (streak >= 7)
            recs.Add(new Recommendation { Emoji = "🔥", Title = $"{streak}-day streak — incredible!",
                Body = "Consistency is the most underrated superpower. Your reflection practice is building real self-awareness." });
        else if (streak < 3)
            recs.Add(new Recommendation { Emoji = "📖", Title = "Build the habit",
                Body = "Try journaling at the same time each day — right before bed works well. Small rituals compound." });

        return recs.Take(4).ToList();
    }
}
