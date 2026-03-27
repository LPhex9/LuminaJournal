using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LuminaJournal.Models;

namespace LuminaJournal.ViewModels;

public partial class NewEntryViewModel : ObservableObject
{
    private readonly Services.DatabaseService _db = App.Database;
    private JournalEntry? _existingEntry;

    // ── Text fields ───────────────────────────────────────────────────────────

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSave))]
    private string _note = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSave))]
    private string _gratitude = "";

    // ── Mood ──────────────────────────────────────────────────────────────────

    [ObservableProperty]
    [NotifyPropertyChangedFor(
        nameof(IsMood1), nameof(IsMood2), nameof(IsMood3),
        nameof(IsMood4), nameof(IsMood5))]
    private int _mood = 3;

    public bool IsMood1 => Mood == 1;
    public bool IsMood2 => Mood == 2;
    public bool IsMood3 => Mood == 3;
    public bool IsMood4 => Mood == 4;
    public bool IsMood5 => Mood == 5;

    // ── Energy ────────────────────────────────────────────────────────────────

    [ObservableProperty]
    [NotifyPropertyChangedFor(
        nameof(IsEnergy1), nameof(IsEnergy2), nameof(IsEnergy3),
        nameof(IsEnergy4), nameof(IsEnergy5))]
    private int _energy = 3;

    public bool IsEnergy1 => Energy == 1;
    public bool IsEnergy2 => Energy == 2;
    public bool IsEnergy3 => Energy == 3;
    public bool IsEnergy4 => Energy == 4;
    public bool IsEnergy5 => Energy == 5;

    // ── State ─────────────────────────────────────────────────────────────────

    [ObservableProperty] private bool _isEditing;
    [ObservableProperty] private bool _isLoading = true;

    public bool CanSave =>
        !string.IsNullOrWhiteSpace(Note) || !string.IsNullOrWhiteSpace(Gratitude);

    // ── Tag booleans — declared manually so the compiler always sees them ─────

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
        if (_existingEntry == null) return;
        await _db.DeleteEntryAsync(_existingEntry);
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task SaveEntry()
    {
        var entry = _existingEntry
            ?? new JournalEntry { Date = DateTime.Today.ToString("yyyy-MM-dd") };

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
        _existingEntry = await _db.GetEntryByDateAsync(DateTime.Today.ToString("yyyy-MM-dd"));

        if (_existingEntry != null)
        {
            IsEditing  = true;
            Note       = _existingEntry.Note;
            Mood       = _existingEntry.Mood;
            Energy     = _existingEntry.Energy;
            Gratitude  = _existingEntry.Gratitude;

            var tags = _existingEntry.TagList;
            IsWorkSelected     = tags.Contains("work");
            IsSocialSelected   = tags.Contains("social");
            IsHealthSelected   = tags.Contains("health");
            IsPersonalSelected = tags.Contains("personal");
            IsCreativeSelected = tags.Contains("creative");
        }

        IsLoading = false;
    }
}
