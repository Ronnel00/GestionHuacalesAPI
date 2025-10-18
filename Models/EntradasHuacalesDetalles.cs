using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionHuacales.Models
{
    public class EntradasHuacalesDetalles
    {
        [Key]
        public int DetalleId { get; set; }

        [ForeignKey("EntradaHuacales")]
        public int IdEntrada { get; set; }

        [ForeignKey("TipoHuacal")]
        public int TipoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public int Cantidad { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "El costo debe ser mayor a 0.")]
        public decimal Costo { get; set; }

        public decimal Precio { get; set; }

        public virtual EntradasHuacales EntradaHuacales { get; set; } = null!;
        public virtual TiposHuacales TipoHuacal { get; set; } = null!;
    }
}
