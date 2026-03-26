using LuminaJournal.Models;
using LuminaJournal.ViewModels;

namespace LuminaJournal.Views;

public partial class InsightsPage : ContentPage
{
    private readonly InsightsViewModel _vm = new();

    public InsightsPage()
    {
        InitializeComponent();
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();

        // Wire up custom IDrawable charts after data is loaded
        MoodGraphicsView.Drawable   = _vm.MoodChart;
        EnergyGraphicsView.Drawable = _vm.EnergyChart;
        MoodGraphicsView.Invalidate();
        EnergyGraphicsView.Invalidate();

        // Build stacked mood bar programmatically
        BuildMoodBar();
    }

    private void BuildMoodBar()
    {
        MoodStackedBar.ColumnDefinitions.Clear();
        MoodStackedBar.Children.Clear();

        var total = _vm.MoodDistribution.Sum(m => m.Count);
        if (total == 0) return;

        string[] moodColors = { "#EF4444", "#F97316", "#FACC15", "#22C55E", "#06B6D4" };
        int col = 0;

        foreach (var mc in _vm.MoodDistribution)
        {
            if (mc.Count == 0) continue;
            double frac = (double)mc.Count / total;
            MoodStackedBar.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(frac, GridUnitType.Star) });

            bool isFirst = col == 0;
            bool isLast  = col == _vm.MoodDistribution.Count(m => m.Count > 0) - 1;
            var box = new BoxView
            {
                BackgroundColor = Color.FromArgb(moodColors[mc.Mood - 1]),
                CornerRadius    = new CornerRadius(
                    isFirst ? 8 : 0, isLast  ? 8 : 0,
                    isFirst ? 8 : 0, isLast  ? 8 : 0),
                HeightRequest = 16
            };
            Grid.SetColumn(box, col++);
            MoodStackedBar.Children.Add(box);
        }
    }
}
