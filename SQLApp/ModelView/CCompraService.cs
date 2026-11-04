using SQLApp.Model;

namespace SQLApp.ModelView
{
    public class CCompraService
    {
        // Validação dos dados antes de acessar o banco de dados
        private static async Task Validar(CCompra c)
        {
            if (c.DataCompra == default)
                throw new ArgumentException("Informe a data da compra.");

            var db = await CBancoDados.GetConexao();

            if (await db.FindAsync<CCliente>(c.CodigoCliente) == null)
                throw new ArgumentException("Selecione um cliente válido.");
        }

        // Método para inserir uma compra no banco de dados SQLite
        public async Task<int> InsertCompra(CCompra c)
        {
            await Validar(c);
            var db = await CBancoDados.GetConexao();

            // O valor total vem dos itens; uma compra nova ainda não tem itens
            c.ValorTotal = 0;
            return await db.InsertAsync(c);
        }

        // Método para atualizar uma compra no banco de dados SQLite
        public async Task<int> UpdateCompra(CCompra c)
        {
            await Validar(c);
            var db = await CBancoDados.GetConexao();

            var atual = await db.FindAsync<CCompra>(c.CodigoCompra);
            if (atual == null)
                throw new ArgumentException("Compra não encontrada.");

            // O valor total só muda quando os itens mudam
            c.ValorTotal = atual.ValorTotal;
            return await db.UpdateAsync(c);
        }

        // Método para excluir uma compra e os seus itens
        public async Task DeleteCompra(int codigoCompra)
        {
            var db = await CBancoDados.GetConexao();

            if (await db.FindAsync<CCompra>(codigoCompra) == null)
                throw new ArgumentException("Compra não encontrada.");

            await db.RunInTransactionAsync(conn =>
            {
                conn.Execute("DELETE FROM ItemCompra WHERE CodigoCompra = ?", codigoCompra);
                conn.Delete<CCompra>(codigoCompra);
            });
        }

        // Método para obter todas as compras do banco de dados SQLite
        public async Task<List<CCompra>> GetCompras()
        {
            var db = await CBancoDados.GetConexao();
            return await db.Table<CCompra>().ToListAsync();
        }

        // Método para consultar uma compra pelo código
        public async Task<CCompra?> ConsultarCodigo(int codigoCompra)
        {
            var db = await CBancoDados.GetConexao();
            return await db.FindAsync<CCompra>(codigoCompra);
        }
    }
}
