using MauiAppProjetoJulia.Helpers;
using MauiAppProjetoJulia.Models;
using System.Net.Mail;

namespace MauiAppProjetoJulia.Views
{
    public partial class Cadastro : ContentPage
    {
        private SQLiteDatabaseHelperUser _databaseUser;
        public Cadastro(SQLiteDatabaseHelperUser databaseUser)
        {
            InitializeComponent();
            _databaseUser = databaseUser;

            data_Nasc.MaximumDate = DateTime.Today;
        }
        private async void Button_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_usuario.Text) ||
                string.IsNullOrWhiteSpace(txt_email.Text) ||
                string.IsNullOrWhiteSpace(txt_senha.Text))
            {
                await DisplayAlert("Erro", "Todos os campos são obrigatórios.", "Ok");
                return; 
            }

            if (txt_senha.Text.Length < 6)
            {
                await DisplayAlert("Erro", "A senha deve ter pelo menos 6 caracteres.", "Ok");
                return;
            }

            try
            {
                _ = new MailAddress(txt_email.Text);
            }
            catch (Exception)
            {
                await DisplayAlert("Erro", "Formato de e-mail inválido.", "Ok");
                return;
            }


            try
            {
                DadosUsuario user = new DadosUsuario
                {
                    Usuario = txt_usuario.Text.Trim(),
                    DataNasc = data_Nasc.Date,
                    Email = txt_email.Text.Trim(),
                    Senha = txt_senha.Text
                };

                await _databaseUser.SaveUserAsync(user);

                await DisplayAlert("Sucesso", "Usuário cadastrado!", "Ok");

                await SecureStorage.Default.SetAsync("usuario_logado", user.Usuario);

                App.Current.MainPage = new MainPage();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", ex.Message, "Ok");
            }
        }
    }
}