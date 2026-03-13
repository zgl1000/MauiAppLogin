namespace MauiAppLogin
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(Protegida), typeof(Protegida));
            Routing.RegisterRoute(nameof(Login), typeof(Login));
        }
    }
}
