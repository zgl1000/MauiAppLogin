namespace MauiAppLogin;

public partial class Login : ContentPage
{
    private readonly List<DadosUsuario> listaUsuarios = new List<DadosUsuario>()
	{
		new DadosUsuario() { Usuario = "usuario1", Senha = "123456" },
		new DadosUsuario() { Usuario = "jose", Senha = "1234" },
		new DadosUsuario() { Usuario = "usuario2", Senha = "131421" }
    };

    public Login()
	{
		InitializeComponent();
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
		try
		{
			DadosUsuario dadosDigitados = new DadosUsuario()
			{
				Usuario = txt_usuario.Text,
				Senha = txt_senha.Text
            };

			if (listaUsuarios.Any(x => x.Usuario == dadosDigitados.Usuario && x.Senha == dadosDigitados.Senha)) 
			{ 
				await SecureStorage.Default.SetAsync("usuarioLogado", dadosDigitados.Usuario);

                // await Shell.Current.GoToAsync($"//{nameof(Protegida)}");

                await Navigation.PushAsync(new Protegida());
            }
			else
			{
				throw new Exception("Usuário ou senha incorretos.");
			}
        }
		catch (Exception ex)
		{
			await DisplayAlertAsync("Ops", ex.Message, "Fechar");
		}
    }
}