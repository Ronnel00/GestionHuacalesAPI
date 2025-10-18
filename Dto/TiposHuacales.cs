using GestionHuacales.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace GestionHuacales.Dto
{
    public class TiposHuacalesDto
    {
        public int TipoId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int Existencia { get; set; }
    }
}
