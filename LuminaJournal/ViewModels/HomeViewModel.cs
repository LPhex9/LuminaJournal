using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LuminaJournal.Models;
using System.Collections.ObjectModel;

namespace LuminaJournal.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly Services.DatabaseService _db = App.Database;
    private readonly Services.InsightsService _insights = App.Insights;

    [ObservableProperty] private JournalEntry? _todaysEntry;
    [ObservableProperty] private int _totalCount;
    [ObservableProperty] private float _avgMood;
    [ObservableProperty] private float _avgEnergy;
    [ObservableProperty] private int _streak;
    [ObservableProperty] private bool _isLoading = true;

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
    public ObservableCollection<JournalEntry> RecentEntries { get; } = new();
    public bool HasRecentEntries => RecentEntries.Count > 0;
    public string AvgMoodStr => AvgMood > 0 ? AvgMood.ToString("F1") : "--";
    public string AvgEnergyStr => AvgEnergy > 0 ? AvgEnergy.ToString("F1") : "--";
    public string StreakLabel => Streak == 1 ? "1 Day" : $"{Streak} Days";

    public string Greeting => DateTime.Now.Hour switch
    {
        >= 5 and < 12 => "Good Morning",
        >= 12 and < 18 => "Good Afternoon",
        _ => "Good Evening"
    };

    public async Task LoadDataAsync()
    {
        IsLoading = true;

        var today = DateTime.Today.ToString("yyyy-MM-dd");
        TodaysEntry = await _db.GetLatestEntryByDateAsync(today);
        HasTodaysEntry = TodaysEntry != null;
        TotalCount = await _db.GetTotalCountAsync();

        var recent = await _db.GetRecentEntriesAsync(10);
        RecentEntries.Clear();

        foreach (var e in recent)
        {
            // If we have a 'today' entry shown in the top card, don't show it again in the list
            if (TodaysEntry != null && e.Id == TodaysEntry.Id) continue;
            RecentEntries.Add(e);
        }

        OnPropertyChanged(nameof(HasRecentEntries));

        var last30 = await _db.GetEntriesFromDateAsync(DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd"));
        var data = _insights.Compute(last30);
        AvgMood = data.AverageMood;
        AvgEnergy = data.AverageEnergy;
        Streak = data.Streak;

        OnPropertyChanged(nameof(AvgMoodStr));
        OnPropertyChanged(nameof(AvgEnergyStr));
        OnPropertyChanged(nameof(StreakLabel));

        IsLoading = false;
    }

    [RelayCommand]
    private async Task GoToNewEntry() => await Shell.Current.GoToAsync("newentry");

    [RelayCommand]
    private async Task GoToHistory() => await Shell.Current.GoToAsync("history");

    [RelayCommand]
    private async Task GoToInsights() => await Shell.Current.GoToAsync("insights");

    [RelayCommand]
    private async Task EditTodaysEntry()
    {
        if (TodaysEntry != null)
            await Shell.Current.GoToAsync($"newentry?id={TodaysEntry.Id}");
    }

    [RelayCommand]
    private async Task EditEntry(JournalEntry entry)
    {
        if (entry != null)
            await Shell.Current.GoToAsync($"newentry?id={entry.Id}");
    }
}