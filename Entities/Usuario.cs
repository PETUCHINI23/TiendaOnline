using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TiendaOnlineAPI.Entities;
[Table("Usuarios")]
public class Usuario : IEntity {
 [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int Id {get;set;}
 [Required, MaxLength(100), Column("Nombre")] public string Nombre {get;set;} = "";
 [Required, MaxLength(150)] public string Email {get;set;} = "";
 [Required, MaxLength(500)] public string PasswordHash {get;set;} = "";
 public DateTime FechaRegistro {get;set;} = DateTime.UtcNow;
 public virtual ICollection<Pedido> Pedidos {get;set;} = new List<Pedido>();
}