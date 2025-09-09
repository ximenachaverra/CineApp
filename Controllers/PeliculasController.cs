using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CineApp.Data;
using CineApp.Models;
using System.Linq;

namespace CineApp.Controllers
{
    public class PeliculasController : Controller
    {
        private readonly ApplicationDbContext _context;
        public PeliculasController(ApplicationDbContext context) => _context = context;

        // Index: paginación + filtro + muestra grid
        public async Task<IActionResult> Index(string filtro, int pagina = 1)
        {
            int porPagina = 6;
            var query = _context.Peliculas.Include(p => p.Calificaciones).AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                query = query.Where(p => p.Titulo.Contains(filtro) || p.Genero.Contains(filtro));
            }

            var total = await query.CountAsync();
            var peliculas = await query
                .OrderBy(p => p.Titulo)
                .Skip((pagina - 1) * porPagina)
                .Take(porPagina)
                .ToListAsync();

            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = (int)Math.Ceiling((double)total / porPagina);
            ViewBag.Filtro = filtro;

            return View(peliculas);
        }

        // POST: calificar (no requiere login)
        [HttpPost]
        public async Task<IActionResult> Calificar(int peliculaId, int puntaje, string? usuario)
        {
            if (puntaje < 1 || puntaje > 5) return BadRequest();

            var cal = new Calificacion
            {
                PeliculaId = peliculaId,
                Puntaje = puntaje,
                Usuario = string.IsNullOrWhiteSpace(usuario) ? null : usuario
            };
            _context.Calificaciones.Add(cal);
            await _context.SaveChangesAsync();

            // opcional: devolver nuevo promedio
            var promedio = await _context.Calificaciones
                .Where(c => c.PeliculaId == peliculaId)
                .AverageAsync(c => (double)c.Puntaje);

            return Json(new { success = true, promedio = Math.Round(promedio, 2) });
        }

        // Ranking: top 5 por promedio (requiere login)
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> Ranking()
        {
            var ranking = await _context.Peliculas
                .Select(p => new
                {
                    Pelicula = p,
                    Promedio = p.Calificaciones.Any() ? p.Calificaciones.Average(c => (double?)c.Puntaje) ?? 0 : 0,
                    Votos = p.Calificaciones.Count()
                })
                .OrderByDescending(r => r.Promedio)
                .ThenByDescending(r => r.Votos)
                .Take(5)
                .ToListAsync();

            return View(ranking);
        }

        // Método que retorna nombre de la mejor película (puedes llamar desde anywhere)
        public async Task<string> MejorPelicula()
        {
            var mejor = await _context.Peliculas
                .OrderByDescending(p => p.Calificaciones.Any() ? p.Calificaciones.Average(c => (double?)c.Puntaje) ?? 0 : 0)
                .FirstOrDefaultAsync();

            return mejor?.Titulo ?? "Sin datos";
        }

        // Buscador para autocomplete (opcional)
        [HttpGet]
        public async Task<IActionResult> Buscar(string q)
        {
            var res = await _context.Peliculas
                .Where(p => p.Titulo.Contains(q))
                .Select(p => new { p.Id, p.Titulo })
                .Take(10)
                .ToListAsync();
            return Json(res);
        }
    }
}
