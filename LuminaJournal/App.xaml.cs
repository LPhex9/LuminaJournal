using LuminaJournal.Services;

namespace LuminaJournal;

public partial class App : Application
{
    public static DatabaseService Database { get; private set; } = null!;
    public static InsightsService Insights { get; private set; } = null!;

    public App()
    {
        InitializeComponent();
        Database = new DatabaseService();
        Insights = new InsightsService();
    }

    // Use CreateWindow instead of the obsolete MainPage setter
    protected override Window CreateWindow(IActivationState? activationState)
        => new Window(new AppShell());
}
