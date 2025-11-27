using System.Collections.ObjectModel;
using System.Diagnostics;
using MauiAppProjetoJulia.Shared;
using MauiAppProjetoJulia.Views; 
using MauiAppProjetoJulia.Models;
using MauiAppProjetoJulia.Services;

namespace MauiAppProjetoJulia
{
    public partial class MainPage : ContentPage
    {
        ObservableCollection<Tempo> lista = new ObservableCollection<Tempo>();

        public MainPage()
        {
            InitializeComponent();
            lst_previsoes_tempo.ItemsSource = lista;
        }

        protected async override void OnAppearing()
        {
            base.OnAppearing();
            await AtualizarLista();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if (t != null)
                    {
                        t.Cidade = txt_cidade.Text;
                        t.DataConsulta = DateTime.Now;

                        await App.Db.Insert(t, await LoggedUser.GetId());
                        await AtualizarLista();
                    }
                    else
                    {
                        await DisplayAlert("Erro", "Sem dados de Previsão para esta cidade.", "OK");
                    }

                }
                else
                {
                    await DisplayAlert("Erro", "Preencha a cidade.", "OK");
                }

            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", ex.Message, "OK");
            }
        }

        private async void Button_Logout(object sender, EventArgs e)
        {
            bool confirmacao = await DisplayAlert("Tem Certeza?", "Sair da conta?", "Sim", "Não");

            if (confirmacao)
            {
                SecureStorage.Default.Remove("usuario_logado");
                App.Current.MainPage = new Login(App.DbUser);
            }
        }
        private async void lst_previsoes_tempo_Refreshing(object sender, EventArgs e)
        {
            lst_previsoes_tempo.IsRefreshing = true;
            await AtualizarLista();
            lst_previsoes_tempo.IsRefreshing = false;
        }

        private void lst_previsoes_tempo_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {

        }

        private async void txt_search_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                string q = e.NewTextValue;

                if (string.IsNullOrWhiteSpace(q))
                {
                    await AtualizarLista();
                }
                else
                {
                    lista.Clear();
                    List<Tempo> tmp = await App.Db.Search(q, await LoggedUser.GetId());
                    tmp.ForEach(i => lista.Add(i));
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", ex.Message, "OK");
            }
        }

        private async void MenuItem_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (sender is not MenuItem selecinado) return;
                if (selecinado.BindingContext is not Tempo t) return;

                bool confirm = await DisplayAlert(
                    "Tem Certeza?", $"Remover previsão para {t.Cidade}?", "Sim", "Não");

                if (confirm)
                {
                    await App.Db.Delete(t.Id, await LoggedUser.GetId());
                    lista.Remove(t);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", ex.Message, "OK");
            }
        }

        private async Task AtualizarLista()
        {
            try
            {
                lista.Clear();

                var items = await App.Db.GetAllByUserId(await LoggedUser.GetId());
                foreach (var i in items)
                {
                    lista.Add(i);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", ex.Message, "OK");
            }
        }
    }

}
