using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LuminaJournal.Charts;
using LuminaJournal.Models;
using System.Collections.ObjectModel;

namespace LuminaJournal.ViewModels;

public partial class InsightsViewModel : ObservableObject
{
    private readonly Services.DatabaseService _db       = App.Database;
    private readonly Services.InsightsService _insights = App.Insights;

    [ObservableProperty] private float  _averageMood;
    [ObservableProperty] private float  _averageEnergy;
    [ObservableProperty] private int    _streak;
    [ObservableProperty] private int    _totalEntries;
    [ObservableProperty] private bool   _hasEnoughData;
    [ObservableProperty] private double _dataProgress;
    [ObservableProperty] private bool   _isLoading = true;
    [ObservableProperty] private int    _maxTagCount = 1;

    public MoodChartDrawable   MoodChart   { get; } = new();
    public EnergyChartDrawable EnergyChart { get; } = new();

    public ObservableCollection<MoodCount>     MoodDistribution { get; } = new();
    public ObservableCollection<TagCount>      TopTags          { get; } = new();
    public ObservableCollection<Recommendation> Recommendations  { get; } = new();

    public string AverageMoodStr   => AverageMood   > 0 ? AverageMood.ToString("F1")   : "--";
    public string AverageEnergyStr => AverageEnergy > 0 ? AverageEnergy.ToString("F1") : "--";

    public async Task LoadAsync()
    {
        IsLoading = true;

        var entries = await _db.GetEntriesFromDateAsync(
            DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd"));

        var data = _insights.Compute(entries);

        AverageMood    = data.AverageMood;
        AverageEnergy  = data.AverageEnergy;
        Streak         = data.Streak;
        TotalEntries   = data.TotalEntries;
        HasEnoughData  = data.HasEnoughData;
        DataProgress   = Math.Min(1.0, data.TotalEntries / 3.0);

        // Charts
        MoodChart.Data   = data.MoodTrend;
        EnergyChart.Data = data.EnergyTrend;

        // Collections
        MoodDistribution.Clear();
        foreach (var m in data.MoodDistribution) MoodDistribution.Add(m);

        TopTags.Clear();
        foreach (var t in data.TopTags) TopTags.Add(t);
        MaxTagCount = data.TopTags.Count > 0 ? data.TopTags.Max(t => t.Count) : 1;

        Recommendations.Clear();
        foreach (var r in data.Recommendations) Recommendations.Add(r);

        OnPropertyChanged(nameof(AverageMoodStr));
        OnPropertyChanged(nameof(AverageEnergyStr));

        IsLoading = false;
    }

    [RelayCommand]
    private async Task GoBack() => await Shell.Current.GoToAsync("..");
}
