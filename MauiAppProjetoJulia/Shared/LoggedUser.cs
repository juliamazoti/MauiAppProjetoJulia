using MauiAppProjetoJulia.Models;

namespace MauiAppProjetoJulia.Shared
{
    public static class LoggedUser
    {
        public static async Task<int> GetId()
        {
            string username = await SecureStorage.Default.GetAsync("usuario_logado");

            var db = App.DbUser;

            DadosUsuario user = await db.GetByUsername(username);

            return user.Id;
        }
    }
}
