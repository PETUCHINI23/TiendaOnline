using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TiendaOnlineAPI.Entities;
[Table("Productos")]
public class Producto : IEntity {
 [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int Id {get;set;}
 [ForeignKey(nameof(Categoria))] public int CategoriaId {get;set;}
 [Required, MaxLength(120)] public string Nombre {get;set;} = "";
 [MaxLength(500)] public string? Descripcion {get;set;}
 [Column(TypeName="decimal(10,2)")] public decimal Precio {get;set;}
 public int Stock {get;set;}
 [MaxLength(500)] public string? ImagenUrl {get;set;}
 public virtual Categoria? Categoria {get;set;}
 public virtual ICollection<DetallePedido> DetallesPedido {get;set;} = new List<DetallePedido>();
}