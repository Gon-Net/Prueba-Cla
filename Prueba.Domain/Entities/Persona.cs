namespace Prueba.Domain.Entities
{
    public class Persona
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
