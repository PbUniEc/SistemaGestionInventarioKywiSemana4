using System.ComponentModel.DataAnnotations;

namespace SistemaGestionInventario.Models
{
    public class ProductoModel
    {
        [Key]
        public int ProductoId { get; set; }

        public string Nombre { get; set; }

        public decimal Precio { get; set; }

        public int Stock { get; set; }

        public string Codigo { get; set; }

        public int CategoriaId { get; set; }

        public CategoriaModel? Categoria { get; set; }

        public int ProveedorId { get; set; }

        public ProveedorModel? Proveedor { get; set; }

        public ICollection<VentaModel>? Ventas { get; set; }
    }
}