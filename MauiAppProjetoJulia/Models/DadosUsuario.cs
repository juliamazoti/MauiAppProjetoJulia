using SQLite;

namespace MauiAppProjetoJulia
{
    public class DadosUsuario
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Usuario { get; set; }
        public DateTime DataNasc { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
    }
}
