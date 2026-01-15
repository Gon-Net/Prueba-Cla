namespace Prueba.Application.DTOs
{
    public class UpdatePersonaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
