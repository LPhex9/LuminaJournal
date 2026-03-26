using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LuminaJournal.Models;
using System.Collections.ObjectModel;

namespace LuminaJournal.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly Services.DatabaseService  _db       = App.Database;
    private readonly Services.InsightsService  _insights = App.Insights;

    [ObservableProperty] private JournalEntry? _todaysEntry;
    [ObservableProperty] private int           _totalCount;
    [ObservableProperty] private float         _avgMood;
    [ObservableProperty] private float         _avgEnergy;
    [ObservableProperty] private int           _streak;
    [ObservableProperty] private bool          _isLoading = true;

    public ObservableCollection<JournalEntry> RecentEntries { get; } = new();

    public string Greeting => DateTime.Now.Hour switch
    {
        < 12 => "GOOD MORNING",
        < 17 => "GOOD AFTERNOON",
        _    => "GOOD EVENING"
    };

    public string TodayLabel => DateTime.Today.ToString("dddd, MMMM d");

    public async Task LoadDataAsync()
    {
        IsLoading = true;

        var today  = DateTime.Today.ToString("yyyy-MM-dd");
        TodaysEntry = await _db.GetEntryByDateAsync(today);
        TotalCount  = await _db.GetTotalCountAsync();

        var recent = await _db.GetRecentEntriesAsync(5);
        RecentEntries.Clear();
        foreach (var e in recent) RecentEntries.Add(e);

        var last30 = await _db.GetEntriesFromDateAsync(
            DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd"));
        var data    = _insights.Compute(last30);
        AvgMood     = data.AverageMood;
        AvgEnergy   = data.AverageEnergy;
        Streak      = data.Streak;

        IsLoading = false;
    }

    [RelayCommand]
    private async Task GoToNewEntry() =>
        await Shell.Current.GoToAsync("newentry");

    [RelayCommand]
    private async Task GoToHistory() =>
        await Shell.Current.GoToAsync("history");

    [RelayCommand]
    private async Task GoToInsights() =>
        await Shell.Current.GoToAsync("insights");
}
