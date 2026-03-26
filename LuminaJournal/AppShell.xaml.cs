using LuminaJournal.Views;

namespace LuminaJournal;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("newentry",  typeof(NewEntryPage));
        Routing.RegisterRoute("history",   typeof(HistoryPage));
        Routing.RegisterRoute("insights",  typeof(InsightsPage));
    }
}
