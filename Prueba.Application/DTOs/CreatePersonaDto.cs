namespace Prueba.Application.DTOs
{
    public class CreatePersonaDto
    {
        public string Nombre { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
