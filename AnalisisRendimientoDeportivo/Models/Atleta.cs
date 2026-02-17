using System.ComponentModel.DataAnnotations;

namespace AnalisisRendimientoDeportivo.Models
{
    public class Atleta
    {

        public Guid id { get; set; }

        public required string nombre { get; set; }
        public double velocidad { get; set; }
        public double distancia { get; set; }
        public double tiempo { get; set; }
    }
}