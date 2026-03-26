using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LuminaJournal.Models;
using System.Collections.ObjectModel;

namespace LuminaJournal.ViewModels;

public partial class HistoryViewModel : ObservableObject
{
    private readonly Services.DatabaseService _db = App.Database;
    private List<JournalEntry> _allEntries = new();

    [ObservableProperty] private string _searchQuery = "";
    [ObservableProperty] private int    _filterMood  = 0;   // 0 = all
    [ObservableProperty] private bool   _isLoading   = true;
    [ObservableProperty] private bool   _isEmpty     = false;

    public ObservableCollection<EntryGroup> GroupedEntries { get; } = new();

    partial void OnSearchQueryChanged(string value) => ApplyFilter();
    partial void OnFilterMoodChanged(int value)     => ApplyFilter();

    public async Task LoadAsync()
    {
        IsLoading = true;
        _allEntries = await _db.GetAllEntriesAsync();
        ApplyFilter();
        IsLoading = false;
    }

    private void ApplyFilter()
    {
        var filtered = _allEntries
            .Where(e =>
                (FilterMood == 0 || e.Mood == FilterMood) &&
                (string.IsNullOrWhiteSpace(SearchQuery) ||
                 e.Note.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ||
                 e.Gratitude.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        var grouped = filtered
            .GroupBy(e => e.MonthYear)
            .Select(g => new EntryGroup(g.Key, g.ToList()))
            .ToList();

        GroupedEntries.Clear();
        foreach (var g in grouped) GroupedEntries.Add(g);

        IsEmpty = filtered.Count == 0;
    }

    [RelayCommand]
    private void SetMoodFilter(string param)
    {
        FilterMood = int.TryParse(param, out int v) ? v : 0;
    }

    [RelayCommand]
    private async Task DeleteEntry(JournalEntry entry)
    {
        await _db.DeleteEntryAsync(entry);
        _allEntries.Remove(entry);
        ApplyFilter();
    }

    [RelayCommand]
    private async Task GoBack() => await Shell.Current.GoToAsync("..");
}

// ── Group model for CollectionView grouping ────────────────────────────────

public class EntryGroup : List<JournalEntry>
{
    public string MonthYear { get; }
    public EntryGroup(string monthYear, List<JournalEntry> entries) : base(entries)
        => MonthYear = monthYear;
}
