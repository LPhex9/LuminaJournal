using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LuminaJournal.Models;
using System.Collections.ObjectModel;

namespace LuminaJournal.ViewModels;

public partial class NewEntryViewModel : ObservableObject
{
    private readonly Services.DatabaseService _db = App.Database;

    private JournalEntry? _existingEntry;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSave))]
    private string _note = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSave))]
    private string _gratitude = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsMood1), nameof(IsMood2), nameof(IsMood3), nameof(IsMood4), nameof(IsMood5))]
    private int _mood = 3;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEnergy1), nameof(IsEnergy2), nameof(IsEnergy3), nameof(IsEnergy4), nameof(IsEnergy5))]
    private int _energy = 3;

    [ObservableProperty] private bool _isEditing;
    [ObservableProperty] private bool _isLoading = true;

    // ── Mood booleans ─────────────────────────────────────────────────────────
    public bool IsMood1 => Mood == 1;
    public bool IsMood2 => Mood == 2;
    public bool IsMood3 => Mood == 3;
    public bool IsMood4 => Mood == 4;
    public bool IsMood5 => Mood == 5;

    // ── Energy booleans ───────────────────────────────────────────────────────
    public bool IsEnergy1 => Energy == 1;
    public bool IsEnergy2 => Energy == 2;
    public bool IsEnergy3 => Energy == 3;
    public bool IsEnergy4 => Energy == 4;
    public bool IsEnergy5 => Energy == 5;

    public bool CanSave => !string.IsNullOrWhiteSpace(Note) || !string.IsNullOrWhiteSpace(Gratitude);

    // ── Tags ──────────────────────────────────────────────────────────────────
    public ObservableCollection<string> SelectedTags { get; } = new();

    public static readonly string[] AllTags = { "work", "health", "family", "friends", "personal", "creative" };

    public bool IsTagSelected(string tag) => SelectedTags.Contains(tag);

    [RelayCommand]
    private void ToggleTag(string tag)
    {
        if (SelectedTags.Contains(tag))
            SelectedTags.Remove(tag);
        else
            SelectedTags.Add(tag);

        // Notify the tags list changed (for DataTriggers)
        OnPropertyChanged(nameof(SelectedTags));
    }

    [RelayCommand]
    private void SelectMood(string param)
    {
        if (int.TryParse(param, out int v)) Mood = v;
    }

    [RelayCommand]
    private void SelectEnergy(string param)
    {
        if (int.TryParse(param, out int v)) Energy = v;
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        var today = DateTime.Today.ToString("yyyy-MM-dd");
        _existingEntry = await _db.GetEntryByDateAsync(today);

        if (_existingEntry != null)
        {
            IsEditing = true;
            Note      = _existingEntry.Note;
            Mood      = _existingEntry.Mood;
            Energy    = _existingEntry.Energy;
            Gratitude = _existingEntry.Gratitude;
            SelectedTags.Clear();
            foreach (var t in _existingEntry.TagList) SelectedTags.Add(t);
        }
        IsLoading = false;
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveEntry()
    {
        var entry = _existingEntry ?? new JournalEntry { Date = DateTime.Today.ToString("yyyy-MM-dd") };
        entry.Note      = Note.Trim();
        entry.Mood      = Mood;
        entry.Energy    = Energy;
        entry.Gratitude = Gratitude.Trim();
        entry.Tags      = string.Join(",", SelectedTags);
        entry.Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        await _db.SaveEntryAsync(entry);
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task GoBack() => await Shell.Current.GoToAsync("..");
}
