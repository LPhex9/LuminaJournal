using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LuminaJournal.Models;

namespace LuminaJournal.ViewModels;

/// <summary>
/// Supports creating NEW entries any time (multiple per day).
/// Pass an existing entry Id via query param "?id=X" to edit that specific entry.
/// </summary>
[QueryProperty(nameof(EditId), "id")]
public partial class NewEntryViewModel : ObservableObject
{
    private readonly Services.DatabaseService _db = App.Database;
    private JournalEntry? _editingEntry;

    // ── Query param for editing ───────────────────────────────────────────────
    [ObservableProperty] private int _editId = 0;
    partial void OnEditIdChanged(int value) { /* LoadAsync checks this */ }

    // ── Fields ────────────────────────────────────────────────────────────────

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSave))]
    private string _note = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSave))]
    private string _gratitude = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsMood1),nameof(IsMood2),nameof(IsMood3),nameof(IsMood4),nameof(IsMood5))]
    private int _mood = 3;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEnergy1),nameof(IsEnergy2),nameof(IsEnergy3),nameof(IsEnergy4),nameof(IsEnergy5))]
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

    public bool CanSave =>
        !string.IsNullOrWhiteSpace(Note) || !string.IsNullOrWhiteSpace(Gratitude);

    // ── Tag booleans (manual — compiler sees them immediately) ────────────────

    private bool _isWorkSelected;
    public bool IsWorkSelected
    {
        get => _isWorkSelected;
        set { if (_isWorkSelected != value) { _isWorkSelected = value; OnPropertyChanged(); } }
    }

    private bool _isSocialSelected;
    public bool IsSocialSelected
    {
        get => _isSocialSelected;
        set { if (_isSocialSelected != value) { _isSocialSelected = value; OnPropertyChanged(); } }
    }

    private bool _isHealthSelected;
    public bool IsHealthSelected
    {
        get => _isHealthSelected;
        set { if (_isHealthSelected != value) { _isHealthSelected = value; OnPropertyChanged(); } }
    }

    private bool _isPersonalSelected;
    public bool IsPersonalSelected
    {
        get => _isPersonalSelected;
        set { if (_isPersonalSelected != value) { _isPersonalSelected = value; OnPropertyChanged(); } }
    }

    private bool _isCreativeSelected;
    public bool IsCreativeSelected
    {
        get => _isCreativeSelected;
        set { if (_isCreativeSelected != value) { _isCreativeSelected = value; OnPropertyChanged(); } }
    }

    // ── Commands ──────────────────────────────────────────────────────────────

    [RelayCommand]
    private void SetMood(string param)
    {
        if (int.TryParse(param, out int v)) Mood = v;
    }

    [RelayCommand]
    private void SelectEnergy(string param)
    {
        if (int.TryParse(param, out int v)) Energy = v;
    }

    [RelayCommand]
    private void ToggleTag(string tag)
    {
        switch (tag.ToLower())
        {
            case "work":     IsWorkSelected     = !IsWorkSelected;     break;
            case "social":   IsSocialSelected   = !IsSocialSelected;   break;
            case "health":   IsHealthSelected   = !IsHealthSelected;   break;
            case "personal": IsPersonalSelected = !IsPersonalSelected; break;
            case "creative": IsCreativeSelected = !IsCreativeSelected; break;
        }
    }

    [RelayCommand]
    private async Task DeleteEntry()
    {
        if (_editingEntry == null) return;
        await _db.DeleteEntryAsync(_editingEntry);
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task SaveEntry()
    {
        // Build or update entry
        var entry = _editingEntry ?? new JournalEntry
        {
            Date      = DateTime.Today.ToString("yyyy-MM-dd"),
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };

        entry.Note      = Note.Trim();
        entry.Mood      = Mood;
        entry.Energy    = Energy;
        entry.Gratitude = Gratitude.Trim();
        entry.Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        var tags = new List<string>();
        if (IsWorkSelected)     tags.Add("work");
        if (IsSocialSelected)   tags.Add("social");
        if (IsHealthSelected)   tags.Add("health");
        if (IsPersonalSelected) tags.Add("personal");
        if (IsCreativeSelected) tags.Add("creative");
        entry.Tags = string.Join(",", tags);

        await _db.SaveEntryAsync(entry);
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task GoBack() => await Shell.Current.GoToAsync("..");

    // ── Load ──────────────────────────────────────────────────────────────────

    public async Task LoadAsync()
    {
        IsLoading = true;
        ResetFields();

        // If EditId was passed, load that specific entry for editing
        if (EditId > 0)
        {
            var all = await _db.GetAllEntriesAsync();
            _editingEntry = all.FirstOrDefault(e => e.Id == EditId);

            if (_editingEntry != null)
            {
                IsEditing  = true;
                Note       = _editingEntry.Note;
                Mood       = _editingEntry.Mood;
                Energy     = _editingEntry.Energy;
                Gratitude  = _editingEntry.Gratitude;

                var tags = _editingEntry.TagList;
                IsWorkSelected     = tags.Contains("work");
                IsSocialSelected   = tags.Contains("social");
                IsHealthSelected   = tags.Contains("health");
                IsPersonalSelected = tags.Contains("personal");
                IsCreativeSelected = tags.Contains("creative");
            }
        }

        IsLoading = false;
    }

    private async Task<List<JournalEntry>> GetAllEntriesAsync()
        => await _db.GetAllEntriesAsync();

    private void ResetFields()
    {
        _editingEntry  = null;
        IsEditing      = false;
        EditId         = 0;
        Note           = "";
        Gratitude      = "";
        Mood           = 3;
        Energy         = 3;
        IsWorkSelected     = false;
        IsSocialSelected   = false;
        IsHealthSelected   = false;
        IsPersonalSelected = false;
        IsCreativeSelected = false;
    }
}
