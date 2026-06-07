using System.ComponentModel.DataAnnotations;

namespace SistemaGestionInventario.Models
{
    public class ProveedorModel
    {
        [Key]
        public int ProveedorId { get; set; }

        public string Nombre { get; set; }

        public string Empresa { get; set; }

        public string Telefono { get; set; }

        public string Email { get; set; }

        public ICollection<ProductoModel>? Productos { get; set; }
    }
}