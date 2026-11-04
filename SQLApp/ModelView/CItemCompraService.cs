using SQLite;
using SQLApp.Model;

namespace SQLApp.ModelView
{
    public class CItemCompraService
    {
        // Validação dos dados antes de acessar o banco de dados.
        // Também calcula o valor parcial: preço do produto x quantidade.
        private static async Task Validar(CItemCompra i)
        {
            if (i.Quantidade <= 0)
                throw new ArgumentException("A quantidade deve ser maior que zero.");

            var db = await CBancoDados.GetConexao();

            if (await db.FindAsync<CCompra>(i.CodigoCompra) == null)
                throw new ArgumentException("Selecione uma compra válida.");

            var produto = await db.FindAsync<CProduto>(i.CodigoProduto);
            if (produto == null)
                throw new ArgumentException("Selecione um produto válido.");

            i.ValorParcial = produto.Preco * i.Quantidade;
        }

        // Recalcula o valor total da compra a partir dos seus itens
        private static void AtualizarTotal(SQLiteConnection conn, int codigoCompra)
        {
            var compra = conn.Find<CCompra>(codigoCompra);
            if (compra == null)
                return;

            compra.ValorTotal = conn.Table<CItemCompra>()
                .Where(i => i.CodigoCompra == codigoCompra)
                .ToList()
                .Sum(i => i.ValorParcial);

            conn.Update(compra);
        }

        // Método para inserir um item no banco de dados SQLite
        public async Task InsertItem(CItemCompra i)
        {
            await Validar(i);
            var db = await CBancoDados.GetConexao();

            await db.RunInTransactionAsync(conn =>
            {
                conn.Insert(i);
                AtualizarTotal(conn, i.CodigoCompra);
            });
        }

        // Método para atualizar um item no banco de dados SQLite
        public async Task UpdateItem(CItemCompra i)
        {
            await Validar(i);
            var db = await CBancoDados.GetConexao();

            var atual = await db.FindAsync<CItemCompra>(i.CodigoItem);
            if (atual == null)
                throw new ArgumentException("Item não encontrado.");

            await db.RunInTransactionAsync(conn =>
            {
                conn.Update(i);
                AtualizarTotal(conn, i.CodigoCompra);

                // Se o item mudou de compra, a compra anterior também muda de total
                if (atual.CodigoCompra != i.CodigoCompra)
                    AtualizarTotal(conn, atual.CodigoCompra);
            });
        }

        // Método para excluir um item do banco de dados SQLite
        public async Task DeleteItem(int codigoItem)
        {
            var db = await CBancoDados.GetConexao();

            var atual = await db.FindAsync<CItemCompra>(codigoItem);
            if (atual == null)
                throw new ArgumentException("Item não encontrado.");

            await db.RunInTransactionAsync(conn =>
            {
                conn.Delete<CItemCompra>(codigoItem);
                AtualizarTotal(conn, atual.CodigoCompra);
            });
        }

        // Método para obter os itens de uma compra
        public async Task<List<CItemCompra>> GetItens(int codigoCompra)
        {
            var db = await CBancoDados.GetConexao();
            return await db.Table<CItemCompra>()
                .Where(i => i.CodigoCompra == codigoCompra).ToListAsync();
        }

        // Método para consultar um item pelo código
        public async Task<CItemCompra?> ConsultarCodigo(int codigoItem)
        {
            var db = await CBancoDados.GetConexao();
            return await db.FindAsync<CItemCompra>(codigoItem);
        }
    }
}
