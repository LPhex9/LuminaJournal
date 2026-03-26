using LuminaJournal.Models;
using LuminaJournal.ViewModels;

namespace LuminaJournal.Views;

public partial class HistoryPage : ContentPage
{
    private readonly HistoryViewModel _vm = new();

    public HistoryPage()
    {
        InitializeComponent();
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }

    private void OnSearchButtonPressed(object sender, EventArgs e)
    {
        // SearchQuery binding handles the filter; no extra work needed
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is JournalEntry entry)
        {
            bool confirm = await DisplayAlert(
                "Delete entry?",
                $"Remove your entry from {entry.DisplayDate}? This cannot be undone.",
                "Delete", "Cancel");

            if (confirm)
                await _vm.DeleteEntryCommand.ExecuteAsync(entry);
        }
    }
}
