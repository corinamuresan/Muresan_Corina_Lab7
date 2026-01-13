namespace MuresanCorinaLab7;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("listpage", typeof(ListPage));
    }
}
