using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TiendaOnlineAPI.Entities;
[Table("Categorias")]
public class Categoria : IEntity {
 [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int Id {get;set;}
 [Required, MaxLength(80)] public string Nombre {get;set;} = "";
 [MaxLength(250)] public string? Descripcion {get;set;}
 public virtual ICollection<Producto> Productos {get;set;} = new List<Producto>();
}