using MauiAppProjetoJulia.Helpers;
using MauiAppProjetoJulia.Views;
using MauiAppProjetoJulia.Models;

namespace MauiAppProjetoJulia;

public partial class Login : ContentPage
{
    private SQLiteDatabaseHelperUser _databaseUser;
    public Login(SQLiteDatabaseHelperUser databaseUser)
    {
        InitializeComponent();
        _databaseUser = databaseUser;
    }

    private void Button_Cadastro(object sender, EventArgs e)
    {
        App.Current.MainPage = new Cadastro(App.DbUser);
    }
    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            string username = txt_usuario.Text;
            string password = txt_senha.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                throw new Exception("Usuário e senha são obrigatórios.");
            }

            DadosUsuario usuario_valido = await _databaseUser.GetUserAsync(username, password);

            System.Diagnostics.Debug.WriteLine($"---> USUARIO: {usuario_valido}");
            System.Diagnostics.Debug.WriteLine($"---> PASSWORD: {password}");

            if (usuario_valido != null)
            {
                await SecureStorage.Default.SetAsync("usuario_logado", usuario_valido.Usuario);
                //App.Current.MainPage = ServiceHelper.GetService<MainPage>();
                App.Current.MainPage = new MainPage();
            }
            else
            {
                throw new Exception("Usuário ou senha incorretos.");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "Fechar");
        }
    }
}