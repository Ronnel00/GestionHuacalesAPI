namespace GestionHuacales.Dto
{
    public class EntradasHuacalesDto
    {
        public string NombreCliente { get; set; }
        public EntradasHuacalesDetallesDto[] Huacales { get; set; } = [];
    }
}
