using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LuminaJournal.Models;

namespace LuminaJournal.ViewModels;

[QueryProperty(nameof(EntryId), "id")]
public partial class NewEntryViewModel : ObservableObject
{
    private readonly Services.DatabaseService _db = App.Database;
    private JournalEntry? _existingEntry;

    [ObservableProperty] private int _entryId;
    [ObservableProperty] private bool _isEditing;
    [ObservableProperty] private bool _isLoading;

    [ObservableProperty][NotifyPropertyChangedFor(nameof(CanSave))] private string _note = "";
    [ObservableProperty][NotifyPropertyChangedFor(nameof(CanSave))] private string _gratitude = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsMood1), nameof(IsMood2), nameof(IsMood3), nameof(IsMood4), nameof(IsMood5))]
    private int _mood = 3;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEnergy1), nameof(IsEnergy2), nameof(IsEnergy3), nameof(IsEnergy4), nameof(IsEnergy5))]
    private int _energy = 3;

    // Mood Selection Helpers
    public bool IsMood1 => Mood == 1;
    public bool IsMood2 => Mood == 2;
    public bool IsMood3 => Mood == 3;
    public bool IsMood4 => Mood == 4;
    public bool IsMood5 => Mood == 5;

    // Energy Selection Helpers
    public bool IsEnergy1 => Energy == 1;
    public bool IsEnergy2 => Energy == 2;
    public bool IsEnergy3 => Energy == 3;
    public bool IsEnergy4 => Energy == 4;
    public bool IsEnergy5 => Energy == 5;

    // Tag Selection Properties
    [ObservableProperty] private bool _isWorkSelected;
    [ObservableProperty] private bool _isSocialSelected;
    [ObservableProperty] private bool _isHealthSelected;
    [ObservableProperty] private bool _isPersonalSelected;
    [ObservableProperty] private bool _isCreativeSelected;

    public bool CanSave => !string.IsNullOrWhiteSpace(Note);

    // FIX: Added missing SetMoodCommand
    [RelayCommand]
    private void SetMood(string val)
    {
        if (int.TryParse(val, out int m)) Mood = m;
    }

    // FIX: Added missing ToggleTagCommand
    [RelayCommand]
    private void ToggleTag(string tag)
    {
        switch (tag.ToLower())
        {
            case "work": IsWorkSelected = !IsWorkSelected; break;
            case "social": IsSocialSelected = !IsSocialSelected; break;
            case "health": IsHealthSelected = !IsHealthSelected; break;
            case "personal": IsPersonalSelected = !IsPersonalSelected; break;
            case "creative": IsCreativeSelected = !IsCreativeSelected; break;
        }
    }

    [RelayCommand]
    private async Task SaveEntry()
    {
        if (!CanSave) return;

        var entry = _existingEntry ?? new JournalEntry();
        entry.Note = Note;
        entry.Gratitude = Gratitude;
        entry.Mood = Mood;
        entry.Energy = Energy;
        entry.Date = DateTime.Today.ToString("yyyy-MM-dd");

        var selectedTags = new List<string>();
        if (IsWorkSelected) selectedTags.Add("work");
        if (IsSocialSelected) selectedTags.Add("social");
        if (IsHealthSelected) selectedTags.Add("health");
        if (IsPersonalSelected) selectedTags.Add("personal");
        if (IsCreativeSelected) selectedTags.Add("creative");
        entry.Tags = string.Join(",", selectedTags);

        await _db.SaveEntryAsync(entry);
        await Shell.Current.GoToAsync("..");
    }

    // FIX: Added missing DeleteEntryCommand
    [RelayCommand]
    private async Task DeleteEntry()
    {
        if (_existingEntry != null)
        {
            bool confirm = await Shell.Current.DisplayAlert("Delete", "Are you sure?", "Yes", "No");
            if (confirm)
            {
                await _db.DeleteEntryAsync(_existingEntry);
                await Shell.Current.GoToAsync("..");
            }
        }
    }

    [RelayCommand]
    private async Task GoBack() => await Shell.Current.GoToAsync("..");

    public async Task LoadAsync()
    {
        IsLoading = true;

        // Load by ID if provided, otherwise check for today's entry
        if (EntryId != 0)
        {
            // Implementation for loading specific ID if your DB service supports it
            // For now, checking today's entry as per previous logic
            _existingEntry = await _db.GetEntryByDateAsync(DateTime.Today.ToString("yyyy-MM-dd"));
        }
        else
        {
            _existingEntry = await _db.GetEntryByDateAsync(DateTime.Today.ToString("yyyy-MM-dd"));
        }

        if (_existingEntry != null)
        {
            IsEditing = true;
            Note = _existingEntry.Note;
            Gratitude = _existingEntry.Gratitude;
            Mood = _existingEntry.Mood;
            Energy = _existingEntry.Energy;

            var tags = _existingEntry.TagList;
            IsWorkSelected = tags.Contains("work");
            IsSocialSelected = tags.Contains("social");
            IsHealthSelected = tags.Contains("health");
            IsPersonalSelected = tags.Contains("personal");
            IsCreativeSelected = tags.Contains("creative");
        }

        IsLoading = false;
    }
}