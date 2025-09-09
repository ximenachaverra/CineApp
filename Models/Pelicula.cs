namespace CineApp.Models
{
    public class Pelicula
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Sinopsis { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public string Genero { get; set; } = string.Empty;
        public string PosterUrl { get; set; } = string.Empty;

        public ICollection<Calificacion> Calificaciones { get; set; } = new List<Calificacion>();
    }
}
