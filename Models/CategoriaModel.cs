using System.ComponentModel.DataAnnotations;

namespace SistemaGestionInventario.Models
{
    public class CategoriaModel
    {
        [Key]
        public int CategoriaId { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public string Estado { get; set; }

        public DateTime FechaRegistro { get; set; }

        public ICollection<ProductoModel>? Productos { get; set; }
    }
}