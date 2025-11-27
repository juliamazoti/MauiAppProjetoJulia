using MauiAppProjetoJulia.Views;

namespace MauiAppProjetoJulia
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();  

            Routing.RegisterRoute(nameof(Cadastro), typeof(Cadastro));
            Routing.RegisterRoute(nameof(Login), typeof(Login));
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
        }
    }
}
