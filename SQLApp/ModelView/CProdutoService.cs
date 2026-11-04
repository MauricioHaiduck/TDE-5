using SQLApp.Model;

namespace SQLApp.ModelView
{
    public class CProdutoService
    {
        // Validação dos dados antes de acessar o banco de dados
        private static void Validar(CProduto p)
        {
            if (string.IsNullOrWhiteSpace(p.NomeProduto) || p.NomeProduto.Trim().Length > 50)
                throw new ArgumentException("Informe o nome do produto, com até 50 caracteres.");

            if (string.IsNullOrWhiteSpace(p.Tipo) || p.Tipo.Trim().Length > 50)
                throw new ArgumentException("Informe o tipo, com até 50 caracteres.");

            if (p.Preco <= 0)
                throw new ArgumentException("O preço deve ser maior que zero.");

            if (p.QtdEstoque < 0)
                throw new ArgumentException("A quantidade em estoque não pode ser negativa.");

            p.NomeProduto = p.NomeProduto.Trim();
            p.Tipo = p.Tipo.Trim();
        }

        // Método para inserir um produto no banco de dados SQLite
        public async Task<int> InsertProduto(CProduto p)
        {
            Validar(p);
            var db = await CBancoDados.GetConexao();
            return await db.InsertAsync(p);
        }

        // Método para atualizar um produto no banco de dados SQLite
        public async Task<int> UpdateProduto(CProduto p)
        {
            Validar(p);
            var db = await CBancoDados.GetConexao();

            if (await db.FindAsync<CProduto>(p.CodigoProduto) == null)
                throw new ArgumentException("Produto não encontrado.");

            return await db.UpdateAsync(p);
        }

        // Método para excluir um produto do banco de dados SQLite
        public async Task<int> DeleteProduto(int codigoProduto)
        {
            var db = await CBancoDados.GetConexao();

            if (await db.FindAsync<CProduto>(codigoProduto) == null)
                throw new ArgumentException("Produto não encontrado.");

            int itens = await db.Table<CItemCompra>()
                .Where(i => i.CodigoProduto == codigoProduto).CountAsync();

            if (itens > 0)
                throw new ArgumentException("Este produto está em compras e não pode ser excluído.");

            return await db.DeleteAsync<CProduto>(codigoProduto);
        }

        // Método para obter todos os produtos do banco de dados SQLite
        public async Task<List<CProduto>> GetProdutos()
        {
            var db = await CBancoDados.GetConexao();
            return await db.Table<CProduto>().ToListAsync();
        }

        // Método para consultar um produto pelo código
        public async Task<CProduto?> ConsultarCodigo(int codigoProduto)
        {
            var db = await CBancoDados.GetConexao();
            return await db.FindAsync<CProduto>(codigoProduto);
        }

        // Método para consultar produtos por nome (SearchBar)
        public async Task<List<CProduto>> ConsultarNome(string? query)
        {
            var db = await CBancoDados.GetConexao();
            return await db.QueryAsync<CProduto>(
                "SELECT * FROM Produto WHERE NomeProduto LIKE ?", $"%{query}%");
        }

        // Método para obter os produtos ordenados por nome
        public async Task<List<CProduto>> OrdenarPorNome(bool crescente = true)
        {
            var db = await CBancoDados.GetConexao();
            var tabela = db.Table<CProduto>();

            return await (crescente
                ? tabela.OrderBy(p => p.NomeProduto)
                : tabela.OrderByDescending(p => p.NomeProduto)).ToListAsync();
        }
    }
}
