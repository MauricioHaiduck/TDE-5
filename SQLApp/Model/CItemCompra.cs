using SQLite;
using SQLiteNetExtensions.Attributes;

namespace SQLApp.Model
{
    [Table("ItemCompra")]
    public class CItemCompra
    {
        [PrimaryKey, AutoIncrement]
        public int CodigoItem { get; set; }

        // Chave estrangeira para Produto
        [ForeignKey(typeof(CProduto))]
        public int CodigoProduto { get; set; }

        // Chave estrangeira para Compra
        [ForeignKey(typeof(CCompra))]
        public int CodigoCompra { get; set; }

        public int Quantidade { get; set; }

        // Preço do produto multiplicado pela quantidade
        public decimal ValorParcial { get; set; }
    }
}
