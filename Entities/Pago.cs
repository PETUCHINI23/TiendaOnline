using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TiendaOnlineAPI.Entities;
[Table("Pagos")]
public class Pago : IEntity {
 [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int Id {get;set;}
 [ForeignKey(nameof(Pedido))] public int PedidoId {get;set;}
 [Required, MaxLength(40)] public string Metodo {get;set;} = "";
 [Column(TypeName="decimal(10,2)")] public decimal Monto {get;set;}
 public DateTime Fecha {get;set;} = DateTime.UtcNow;
 [Required, MaxLength(30)] public string Estado {get;set;} = "Pendiente";
 public virtual Pedido? Pedido {get;set;}
}