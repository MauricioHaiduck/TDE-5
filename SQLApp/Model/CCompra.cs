using SQLite;
using SQLiteNetExtensions.Attributes;

namespace SQLApp.Model
{
    [Table("Compra")]
    public class CCompra
    {
        [PrimaryKey, AutoIncrement]
        public int CodigoCompra { get; set; }

        public DateTime DataCompra { get; set; }

        // Soma dos valores parciais dos itens da compra
        public decimal ValorTotal { get; set; }

        // Chave estrangeira para Cliente
        [ForeignKey(typeof(CCliente))]
        public int CodigoCliente { get; set; }
    }
}
