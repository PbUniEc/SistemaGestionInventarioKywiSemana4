using System.ComponentModel.DataAnnotations;

namespace SistemaGestionInventario.Models
{
    public class ClienteModel
    {
        [Key]
        public int ClienteId { get; set; }

        public string Nombre { get; set; }

        public string Apellido { get; set; }

        public string Telefono { get; set; }

        public string Email { get; set; }

        public ICollection<VentaModel>? Ventas { get; set; }
    }
}