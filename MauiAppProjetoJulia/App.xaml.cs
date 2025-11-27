

using MauiAppProjetoJulia.Helpers;

namespace MauiAppProjetoJulia
{
    public partial class App : Application
    {
        static SQLiteDatabaseHelper _db;

        public static SQLiteDatabaseHelper Db
        {
            get
            {
                if (_db == null)
                {
                    string path = Path.Combine(
                        Environment.GetFolderPath(
                            Environment.SpecialFolder.LocalApplicationData),
                        "banco_sqlite_tempo.db3");

                    _db = new SQLiteDatabaseHelper(path);
                }

                return _db;
            }
        }

        // ... (seu código existente do _db) ...

        static SQLiteDatabaseHelperUser _dbUser;

        public static SQLiteDatabaseHelperUser DbUser
        {
            get
            {
                if (_dbUser == null)
                {
                    string path = Path.Combine(
                        Environment.GetFolderPath(
                            Environment.SpecialFolder.LocalApplicationData),
                        "banco_usuarios.db3"); // Nome diferente para o banco de usuários

                    System.Diagnostics.Debug.WriteLine($"---> CAMINHO DO BANCO: {path}");

                    _dbUser = new SQLiteDatabaseHelperUser(path);
                }

                return _dbUser;
            }
        }
        public App()
        {
            InitializeComponent();

            MainPage = new Login(DbUser); // _dbUser

            Task.Run(async () =>
            {
                string? usuario_logado = await SecureStorage.Default.GetAsync("usuario_logado");

                if (usuario_logado != null)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        MainPage = new MainPage();
                    });
                }
            });
        }

        protected override Window CreateWindow(IActivationState activationState)
        {
            var window = base.CreateWindow(activationState);

            window.Width = 400;
            window.Height = 600;

            return window;
        }
    }
}
