using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LuminaJournal.Models;
using System.Collections.ObjectModel;

namespace LuminaJournal.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly Services.DatabaseService _db       = App.Database;
    private readonly Services.InsightsService _insights = App.Insights;

    // ── Bindable properties ───────────────────────────────────────────────────

    [ObservableProperty] private JournalEntry? _todaysEntry;
    [ObservableProperty] private int           _totalCount;
    [ObservableProperty] private float         _avgMood;
    [ObservableProperty] private float         _avgEnergy;
    [ObservableProperty] private int           _streak;
    [ObservableProperty] private bool          _isLoading = true;

    // Fix 1: explicit bool so XAML IsVisible bindings work reliably
    private bool _hasTodaysEntry;
    public bool HasTodaysEntry
    {
        get => _hasTodaysEntry;
        private set
        {
            if (_hasTodaysEntry != value)
            {
                _hasTodaysEntry = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(NoTodaysEntry));
            }
        }
    }
    public bool NoTodaysEntry => !HasTodaysEntry;

    // Fix 2: RecentEntries only shows PAST entries (today already shown in the card)
    public ObservableCollection<JournalEntry> RecentEntries { get; } = new();
    public bool HasRecentEntries => RecentEntries.Count > 0;

    // ── Computed strings ──────────────────────────────────────────────────────

    public string Greeting => DateTime.Now.Hour switch
    {
        < 12 => "GOOD MORNING",
        < 17 => "GOOD AFTERNOON",
        _    => "GOOD EVENING"
    };

    public string TodayLabel   => DateTime.Today.ToString("dddd, MMMM d");
    public string AvgMoodStr   => AvgMood   > 0 ? AvgMood.ToString("F1")   : "—";
    public string AvgEnergyStr => AvgEnergy > 0 ? AvgEnergy.ToString("F1") : "—";
    public string StreakLabel   => Streak == 1 ? "1 day" : $"{Streak} days";

    // Daily motivational quote — cycles by day of year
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

    // ── Load ──────────────────────────────────────────────────────────────────

    public async Task LoadDataAsync()
    {
        IsLoading = true;

        var today = DateTime.Today.ToString("yyyy-MM-dd");
        TodaysEntry    = await _db.GetEntryByDateAsync(today);
        HasTodaysEntry = TodaysEntry != null;
        TotalCount     = await _db.GetTotalCountAsync();

        // Fix 2: load recent entries but EXCLUDE today — it's already in the card
        var recent = await _db.GetRecentEntriesAsync(6);
        RecentEntries.Clear();
        foreach (var e in recent.Where(e => e.Date != today))
            RecentEntries.Add(e);

        OnPropertyChanged(nameof(HasRecentEntries));

        // Analytics
        var last30  = await _db.GetEntriesFromDateAsync(
            DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd"));
        var data    = _insights.Compute(last30);
        AvgMood     = data.AverageMood;
        AvgEnergy   = data.AverageEnergy;
        Streak      = data.Streak;

        OnPropertyChanged(nameof(AvgMoodStr));
        OnPropertyChanged(nameof(AvgEnergyStr));
        OnPropertyChanged(nameof(StreakLabel));

        IsLoading = false;
    }

    // ── Commands ──────────────────────────────────────────────────────────────

    [RelayCommand]
    private async Task GoToNewEntry() => await Shell.Current.GoToAsync("newentry");

    [RelayCommand]
    private async Task GoToHistory() => await Shell.Current.GoToAsync("history");

    [RelayCommand]
    private async Task GoToInsights() => await Shell.Current.GoToAsync("insights");
}
