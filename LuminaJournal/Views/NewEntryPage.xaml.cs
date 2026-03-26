using LuminaJournal.ViewModels;

namespace LuminaJournal.Views;

public partial class NewEntryPage : ContentPage
{
    private readonly NewEntryViewModel _vm = new();

    public NewEntryPage()
    {
        InitializeComponent();
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}
