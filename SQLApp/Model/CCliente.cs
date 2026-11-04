using SQLite;

namespace SQLApp.Model
{
    [Table("Cliente")]
    public class CCliente
    {
        [PrimaryKey, AutoIncrement]
        public int CodigoCliente { get; set; }

        [MaxLength(50)]
        public string Nome { get; set; } = string.Empty;

        // long porque um RG de 10 dígitos pode não caber em int
        public long RG { get; set; }

        [MaxLength(14)]
        public string Telefone { get; set; } = string.Empty;
    }
}
