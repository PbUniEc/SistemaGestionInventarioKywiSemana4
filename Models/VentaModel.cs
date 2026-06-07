using System.ComponentModel.DataAnnotations;

namespace SistemaGestionInventario.Models
{
    public class VentaModel
    {
        [Key]
        public int VentaId { get; set; }

        public DateTime FechaVenta { get; set; }

        public int Cantidad { get; set; }

        public decimal Total { get; set; }

        public string Estado { get; set; }

        public int ClienteId { get; set; }

        public ClienteModel? Cliente { get; set; }

        public int ProductoId { get; set; }

        public ProductoModel? Producto { get; set; }
    }
}