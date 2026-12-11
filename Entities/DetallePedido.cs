using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TiendaOnlineAPI.Entities;
[Table("DetallesPedido")]
public class DetallePedido : IEntity {
 [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int Id {get;set;}
 [ForeignKey(nameof(Pedido))] public int PedidoId {get;set;}
 [ForeignKey(nameof(Producto))] public int ProductoId {get;set;}
 public int Cantidad {get;set;}
 [Column(TypeName="decimal(10,2)")] public decimal PrecioUnitario {get;set;}
 public virtual Pedido? Pedido {get;set;}
 public virtual Producto? Producto {get;set;}
}