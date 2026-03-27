using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LuminaJournal.Models;
using System.Collections.ObjectModel;

namespace LuminaJournal.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly Services.DatabaseService _db       = App.Database;
    private readonly Services.InsightsService _insights = App.Insights;

    [ObservableProperty] private JournalEntry? _latestEntry;
    [ObservableProperty] private int           _totalCount;
    [ObservableProperty] private float         _avgMood;
    [ObservableProperty] private float         _avgEnergy;
    [ObservableProperty] private int           _streak;
    [ObservableProperty] private bool          _isLoading = true;

    // How many entries today
    [ObservableProperty] private int _todayCount;

    private bool _hasLatestEntry;
    public bool HasLatestEntry
    {
        get => _hasLatestEntry;
        private set
        {
            if (_hasLatestEntry != value)
            {
                _hasLatestEntry = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(NoLatestEntry));
            }
        }
    }
    public bool NoLatestEntry => !HasLatestEntry;

    // Today's entries for the mini-timeline
    public ObservableCollection<JournalEntry> TodayEntries  { get; } = new();

    // Recent entries (past days only, excluding today)
    public ObservableCollection<JournalEntry> RecentEntries { get; } = new();

    public bool HasTodayEntries  => TodayEntries.Count  > 0;
    public bool HasRecentEntries => RecentEntries.Count > 0;
    public bool HasMultipleToday => TodayCount > 1;

    public string Greeting => DateTime.Now.Hour switch
    {
        < 12 => "GOOD MORNING",
        < 17 => "GOOD AFTERNOON",
        _    => "GOOD EVENING"
    };

    public string TodayLabel    => DateTime.Today.ToString("dddd, MMMM d");
    public string AvgMoodStr    => AvgMood   > 0 ? AvgMood.ToString("F1")   : "—";
    public string AvgEnergyStr  => AvgEnergy > 0 ? AvgEnergy.ToString("F1") : "—";
    public string StreakLabel    => Streak == 1 ? "1 day" : $"{Streak} days";
    public string TodayCountLabel => TodayCount switch
    {
        0 => "No entries yet",
        1 => "1 entry today",
        _ => $"{TodayCount} entries today"
    };

    public string DailyQuote => _quotes[DateTime.Today.DayOfYear % _quotes.Length];

    private static readonly string[] _quotes =
    {
        "Small steps every day lead to big change.",
        "Awareness is the first step to growth.",
        "How you feel today shapes who you become.",
        "Reflection is a superpower.",
        "Every entry is a gift to your future self.",
        "Notice more. React less.",
        "Progress, not perfection.",
        "Your patterns reveal your possibilities.",
        "Consistency beats intensity every time.",
        "Today's feelings are tomorrow's data.",
    };

    public async Task LoadDataAsync()
    {
        IsLoading = true;

        var today = DateTime.Today.ToString("yyyy-MM-dd");

        // Today's entries
        var todayList = await _db.GetEntriesByDateAsync(today);
        TodayEntries.Clear();
        foreach (var e in todayList) TodayEntries.Add(e);
        TodayCount = todayList.Count;

        // Latest entry (could be today or earlier — shown in header card)
        LatestEntry    = todayList.FirstOrDefault() ?? await _db.GetLatestEntryAsync();
        HasLatestEntry = LatestEntry != null;

        // Total count
        TotalCount = await _db.GetTotalCountAsync();

        // Recent — past days only (not today)
        var recent = await _db.GetRecentEntriesAsync(8);
        RecentEntries.Clear();
        foreach (var e in recent.Where(e => e.Date != today).Take(5))
            RecentEntries.Add(e);

        // Analytics
        var last30 = await _db.GetEntriesFromDateAsync(
            DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd"));
        var data   = _insights.Compute(last30);
        AvgMood    = data.AverageMood;
        AvgEnergy  = data.AverageEnergy;
        Streak     = data.Streak;

        OnPropertyChanged(nameof(HasTodayEntries));
        OnPropertyChanged(nameof(HasRecentEntries));
        OnPropertyChanged(nameof(HasMultipleToday));
        OnPropertyChanged(nameof(AvgMoodStr));
        OnPropertyChanged(nameof(AvgEnergyStr));
        OnPropertyChanged(nameof(StreakLabel));
        OnPropertyChanged(nameof(TodayCountLabel));

        IsLoading = false;
    }

    [RelayCommand]
    private async Task GoToNewEntry() => await Shell.Current.GoToAsync("newentry");

    [RelayCommand]
    private async Task GoToHistory() => await Shell.Current.GoToAsync("history");

    [RelayCommand]
    private async Task GoToInsights() => await Shell.Current.GoToAsync("insights");
}
