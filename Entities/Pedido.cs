using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TiendaOnlineAPI.Entities;
[Table("Pedidos")]
public class Pedido : IEntity {
 [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int Id {get;set;}
 [ForeignKey(nameof(Usuario))] public int UsuarioId {get;set;}
 public DateTime Fecha {get;set;} = DateTime.UtcNow;
 [Required, MaxLength(30)] public string Estado {get;set;} = "Pendiente";
 [Column(TypeName="decimal(10,2)")] public decimal Total {get;set;}
 public virtual Usuario? Usuario {get;set;}
 public virtual ICollection<DetallePedido> Detalles {get;set;} = new List<DetallePedido>();
 public virtual ICollection<Pago> Pagos {get;set;} = new List<Pago>();
}