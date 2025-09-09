namespace CineApp.Models
{
    public class Calificacion
    {
        public int Id { get; set; }

        // puntaje 1..5
        public int Puntaje { get; set; }

        // opcional, si queremos guardar usuario (puede ser null)
        public string? Usuario { get; set; }

        // relación
        public int PeliculaId { get; set; }
        public Pelicula? Pelicula { get; set; }

        public DateTime Fecha { get; set; } = DateTime.UtcNow;
    }
}
