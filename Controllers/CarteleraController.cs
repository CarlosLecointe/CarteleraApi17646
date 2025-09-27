using CarteleraApi.Data;
using CarteleraApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarteleraApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]  // /api/cartelera
    public class CarteleraController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CarteleraController(AppDbContext db) => _db = db;

        // GET /api/cartelera
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _db.Cartelera.AsNoTracking().ToListAsync();
            return Ok(data);
        }

        // GET /api/cartelera/{imdbID}
        [HttpGet("{imdbID}")]
        public async Task<IActionResult> GetByImdb(string imdbID)
        {
            var item = await _db.Cartelera.AsNoTracking()
                        .FirstOrDefaultAsync(x => x.imdbID == imdbID);
            if (item == null) return NotFound(new { codError = "404", msgRespuesta = "No encontrado" });
            return Ok(item);
        }

        // POST /api/cartelera
        // Respuesta según tu guía: {"codError":"200","msgRespuesta":"Registro Insertado"}
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CarteleraCreateDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.imdbID) || string.IsNullOrWhiteSpace(dto.Title))
                return BadRequest(new { codError = "400", msgRespuesta = "Solicitud inválida" });

            // convertir Year string -> int?
            int? yearInt = null;
            if (!string.IsNullOrWhiteSpace(dto.Year))
            {
                if (int.TryParse(dto.Year, out var y)) yearInt = y;
                else return BadRequest(new { codError = "400", msgRespuesta = "Year inválido" });
            }

            // (opcional) prevenir duplicados de imdbID
            var exists = await _db.Cartelera.AnyAsync(c => c.imdbID == dto.imdbID);
            if (exists) return BadRequest(new { codError = "400", msgRespuesta = "imdbID ya existe" });

            var entity = new CarteleraItem
            {
                imdbID = dto.imdbID,
                Title = dto.Title,
                Year = yearInt,
                Type = dto.Type,
                Poster = dto.Poster,
                Estado = dto.Estado,
                Description = dto.Description,
                Ubication = dto.Ubication
            };

            _db.Cartelera.Add(entity);
            await _db.SaveChangesAsync();

            return Ok(new { codError = "200", msgRespuesta = "Registro Insertado" });
        }

        // PUT /api/cartelera/{imdbID}  (actualiza por imdbID según el enunciado)
        [HttpPut("{imdbID}")]
        public async Task<IActionResult> Update(string imdbID, [FromBody] CarteleraCreateDto dto)
        {
            var entity = await _db.Cartelera.FirstOrDefaultAsync(x => x.imdbID == imdbID);
            if (entity == null) return NotFound(new { codError = "404", msgRespuesta = "No encontrado" });

            // parse Year
            int? yearInt = entity.Year;
            if (!string.IsNullOrWhiteSpace(dto.Year))
            {
                if (!int.TryParse(dto.Year, out var y))
                    return BadRequest(new { codError = "400", msgRespuesta = "Year inválido" });
                yearInt = y;
            }

            entity.Title = dto.Title ?? entity.Title;
            entity.Year = yearInt;
            entity.Type = dto.Type ?? entity.Type;
            entity.Poster = dto.Poster ?? entity.Poster;
            entity.Estado = dto.Estado ?? entity.Estado;
            entity.Description = dto.Description ?? entity.Description;
            entity.Ubication = dto.Ubication ?? entity.Ubication;

            await _db.SaveChangesAsync();
            return Ok(new { codError = "200", msgRespuesta = "Registro Actualizado" });
        }
    }
}

