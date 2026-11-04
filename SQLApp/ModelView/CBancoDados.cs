using SQLite;
using SQLApp.Model;

namespace SQLApp.ModelView
{
    // Conexão única com o banco, usada por todos os serviços
    public static class CBancoDados
    {
        private static Task<SQLiteAsyncConnection>? _conexao;

        public static Task<SQLiteAsyncConnection> GetConexao()
        {
            // A primeira chamada cria o banco; as demais aguardam a mesma tarefa
            return _conexao ??= Init();
        }

        private static async Task<SQLiteAsyncConnection> Init()
        {
            // Definir o nome do arquivo do banco de dados SQLite
            const string DatabaseFilename = "loja.db3";

            // Define Flags para o SQLite
            const SQLiteOpenFlags Flags =
                SQLiteOpenFlags.ReadWrite |
                SQLiteOpenFlags.Create |
                SQLiteOpenFlags.SharedCache;

            string databasePath = Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);

            var db = new SQLiteAsyncConnection(databasePath, Flags);

            // Cria as tabelas do Modelo Lógico
            await db.CreateTableAsync<CCliente>();
            await db.CreateTableAsync<CProduto>();
            await db.CreateTableAsync<CCompra>();
            await db.CreateTableAsync<CItemCompra>();

            return db;
        }
    }
}
