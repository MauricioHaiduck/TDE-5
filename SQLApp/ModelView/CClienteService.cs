using System.Text.RegularExpressions;
using SQLApp.Model;

namespace SQLApp.ModelView
{
    public class CClienteService
    {
        // Validação dos dados antes de acessar o banco de dados
        private static void Validar(CCliente c)
        {
            if (string.IsNullOrWhiteSpace(c.Nome) || c.Nome.Trim().Length > 50)
                throw new ArgumentException("Informe o nome, com até 50 caracteres.");

            if (c.RG <= 0 || c.RG > 9999999999)
                throw new ArgumentException("Informe um RG numérico, com até 10 dígitos.");

            if (string.IsNullOrWhiteSpace(c.Telefone) || c.Telefone.Trim().Length > 14 ||
                !Regex.IsMatch(c.Telefone.Trim(), @"^[0-9()\-+ ]+$"))
                throw new ArgumentException("Informe um telefone válido, com até 14 caracteres.");

            c.Nome = c.Nome.Trim();
            c.Telefone = c.Telefone.Trim();
        }

        // Método para inserir um cliente no banco de dados SQLite
        public async Task<int> InsertCliente(CCliente c)
        {
            Validar(c);
            var db = await CBancoDados.GetConexao();
            return await db.InsertAsync(c);
        }

        // Método para atualizar um cliente no banco de dados SQLite
        public async Task<int> UpdateCliente(CCliente c)
        {
            Validar(c);
            var db = await CBancoDados.GetConexao();

            if (await db.FindAsync<CCliente>(c.CodigoCliente) == null)
                throw new ArgumentException("Cliente não encontrado.");

            return await db.UpdateAsync(c);
        }

        // Método para excluir um cliente do banco de dados SQLite
        public async Task<int> DeleteCliente(int codigoCliente)
        {
            var db = await CBancoDados.GetConexao();

            if (await db.FindAsync<CCliente>(codigoCliente) == null)
                throw new ArgumentException("Cliente não encontrado.");

            int compras = await db.Table<CCompra>()
                .Where(c => c.CodigoCliente == codigoCliente).CountAsync();

            if (compras > 0)
                throw new ArgumentException("Este cliente possui compras e não pode ser excluído.");

            return await db.DeleteAsync<CCliente>(codigoCliente);
        }

        // Método para obter todos os clientes do banco de dados SQLite
        public async Task<List<CCliente>> GetClientes()
        {
            var db = await CBancoDados.GetConexao();
            return await db.Table<CCliente>().ToListAsync();
        }

        // Método para consultar um cliente pelo código
        public async Task<CCliente?> ConsultarCodigo(int codigoCliente)
        {
            var db = await CBancoDados.GetConexao();
            return await db.FindAsync<CCliente>(codigoCliente);
        }

        // Método para consultar clientes por nome (SearchBar)
        public async Task<List<CCliente>> ConsultarNome(string? query)
        {
            var db = await CBancoDados.GetConexao();
            return await db.QueryAsync<CCliente>(
                "SELECT * FROM Cliente WHERE Nome LIKE ?", $"%{query}%");
        }

        // Método para obter os clientes ordenados por nome
        public async Task<List<CCliente>> OrdenarPorNome(bool crescente = true)
        {
            var db = await CBancoDados.GetConexao();
            var tabela = db.Table<CCliente>();

            return await (crescente
                ? tabela.OrderBy(c => c.Nome)
                : tabela.OrderByDescending(c => c.Nome)).ToListAsync();
        }
    }
}
