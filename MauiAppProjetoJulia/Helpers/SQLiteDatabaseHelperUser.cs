using SQLite;
using System;
using MauiAppProjetoJulia.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiAppProjetoJulia.Helpers
{
    public class SQLiteDatabaseHelperUser
    {

        readonly SQLiteAsyncConnection _database;

        public SQLiteDatabaseHelperUser(string path)
        {
            _database = new SQLiteAsyncConnection(path);
            _database.CreateTableAsync<DadosUsuario>().Wait();
        }

        public async Task<int> SaveUserAsync(DadosUsuario user)
        {
            var existingUser = await _database.Table<DadosUsuario>()
                                          .Where(u => u.Usuario == user.Usuario || u.Email == user.Email)
                                          .FirstOrDefaultAsync();

            if (existingUser != null)
            {
                throw new Exception("Usuário ou E-mail já cadastrado.");
            }

            return await _database.InsertAsync(user);
        }

        public async Task<DadosUsuario> GetByUsername(string username)
        {
            return await _database.Table<DadosUsuario>()
                                  .Where(u => u.Usuario == username)
                                  .FirstOrDefaultAsync();
        }

        public async Task<DadosUsuario> GetUserAsync(string usuario, string senha)
        {
            return await _database.Table<DadosUsuario>()
                                  .Where(u => u.Usuario == usuario && u.Senha == senha)
                                  .FirstOrDefaultAsync();
        }

        public async Task<int> UpdateUserAsync(DadosUsuario user)
        {
            return await _database.UpdateAsync(user);
        }

        public async Task<int> DeleteUserAsync(int id)
        {
            var userToDelete = await _database.Table<DadosUsuario>().Where(u => u.Id == id).FirstOrDefaultAsync();
            if (userToDelete != null)
            {
                return await _database.DeleteAsync(userToDelete);
            }
            return 0;
        }

        public async Task<List<DadosUsuario>> GetAllUsersAsync()
        {
            return await _database.Table<DadosUsuario>().OrderBy(u => u.Usuario).ToListAsync();
        }
        public async Task<List<DadosUsuario>> SearchUserAsync(string query)
        {
            return await _database.Table<DadosUsuario>()
                                  .Where(u => u.Usuario.ToLower().Contains(query.ToLower()) ||
                                              u.Email.ToLower().Contains(query.ToLower()))
                                  .ToListAsync();
        }
    }
}



