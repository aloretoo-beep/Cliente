using System.ComponentModel.DataAnnotations.Schema;

namespace Clientes.Models
{
     [Table("cliente", Schema = "dbo")]
    public class Cliente
    {
         public long id { get; set; }
         public string nombre { get; set; }
         public DateTime fecha_creacion { get; set; } 
        
    }

     public class ClienteCuenta
    {
         public long id { get; set; }
         public long cliente_id{ get; set; }
         public int saldo { get; set; } 
        
    }
}   

