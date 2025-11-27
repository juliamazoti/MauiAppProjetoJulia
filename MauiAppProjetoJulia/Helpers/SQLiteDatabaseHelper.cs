using MauiAppProjetoJulia.Models;
using SQLite;

namespace MauiAppProjetoJulia.Helpers
{
    public class SQLiteDatabaseHelper
    {
        readonly SQLiteAsyncConnection _conn;

        public SQLiteDatabaseHelper(string path)
        {
            _conn = new SQLiteAsyncConnection(path);
            _conn.CreateTableAsync<Tempo>().Wait();
        }

        public Task<int> Insert(Tempo p, int userId)
        {
            p.UserId = userId;
            return _conn.InsertAsync(p);
        }

        public Task<int> Delete(int id, int userId)
        {
            return _conn.Table<Tempo>()
                .Where(t => t.UserId == userId)
                .DeleteAsync(i => i.Id == id);
        }

        public Task<List<Tempo>> GetAllByUserId(int userId)
        {
            return _conn.Table<Tempo>()
                .Where(t => t.UserId == userId)
                .OrderByDescending(i => i.Id).ToListAsync();
        }

        public Task<List<Tempo>> Search(string q, int userId)
        {
            string sql = "SELECT * FROM Tempo t" +
                          " WHERE t.Cidade LIKE '%" + q + "%'" +
                          "   AND t.UserId = " + userId;

            return _conn.QueryAsync<Tempo>(sql);
        }
    } // Fecha classe SQLiteDatabaseHelper
}
