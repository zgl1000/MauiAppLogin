using Microsoft.Extensions.DependencyInjection;

namespace MauiAppLogin
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            string? usuarioLogado = null;

            Task.Run(async () =>
            {
                usuarioLogado = await SecureStorage.Default.GetAsync("usuarioLogado");

                if (usuarioLogado == null)
                {
                    Windows[0].Page = new Login();
                }
                else
                {
                    Windows[0].Page = new Login();
                }
            });
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new NavigationPage(new Login()));

            window.Width = 400;
            window.Height = 600;

            VerificarLogin(window);

            return window;
        }

        private async void VerificarLogin(Window window)
        {
            var usuarioLogado = await SecureStorage.Default.GetAsync("usuarioLogado");

            if (!string.IsNullOrEmpty(usuarioLogado))
            {
                window.Page = new NavigationPage(new Protegida());
            }
        }
    }
}