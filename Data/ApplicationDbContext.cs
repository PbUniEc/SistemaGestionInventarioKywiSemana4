using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SistemaGestionInventario.Models;

namespace SistemaGestionInventario.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ProveedorModel> Proveedores { get; set; }

        public DbSet<CategoriaModel> Categorias { get; set; }

        public DbSet<ProductoModel> Productos { get; set; }

        public DbSet<ClienteModel> Clientes { get; set; }

        public DbSet<VentaModel> Ventas { get; set; }
    }
}