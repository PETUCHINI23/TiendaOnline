using Microsoft.EntityFrameworkCore;
using TiendaOnlineAPI.Entities;
namespace TiendaOnlineAPI.Data;
public class TiendaDbContext(DbContextOptions<TiendaDbContext> options) : DbContext(options)
{
 public DbSet<Usuario> Usuarios => Set<Usuario>();
 public DbSet<Categoria> Categorias => Set<Categoria>();
 public DbSet<Producto> Productos => Set<Producto>();
 public DbSet<Pedido> Pedidos => Set<Pedido>();
 public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();
 public DbSet<Pago> Pagos => Set<Pago>();
 protected override void OnModelCreating(ModelBuilder modelBuilder)
 {
  base.OnModelCreating(modelBuilder);
  modelBuilder.Entity<Usuario>().HasIndex(x=>x.Email).IsUnique();
  modelBuilder.Entity<Categoria>().HasMany(x=>x.Productos).WithOne(x=>x.Categoria).HasForeignKey(x=>x.CategoriaId).OnDelete(DeleteBehavior.Restrict);
  modelBuilder.Entity<Usuario>().HasMany(x=>x.Pedidos).WithOne(x=>x.Usuario).HasForeignKey(x=>x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
  modelBuilder.Entity<Pedido>().HasMany(x=>x.Detalles).WithOne(x=>x.Pedido).HasForeignKey(x=>x.PedidoId).OnDelete(DeleteBehavior.Cascade);
  modelBuilder.Entity<Producto>().HasMany(x=>x.DetallesPedido).WithOne(x=>x.Producto).HasForeignKey(x=>x.ProductoId).OnDelete(DeleteBehavior.Restrict);
  modelBuilder.Entity<Pedido>().HasMany(x=>x.Pagos).WithOne(x=>x.Pedido).HasForeignKey(x=>x.PedidoId).OnDelete(DeleteBehavior.Cascade);
 }
}
