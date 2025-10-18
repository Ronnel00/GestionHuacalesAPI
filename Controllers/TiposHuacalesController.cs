using GestionHuacales.Dto;
using GestionHuacales.Models;
using GestionHuacales.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionHuacales.DAL;

namespace GestionHuacales.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TiposHuacalesController : ControllerBase
    {
        private readonly Contexto _contexto;

        public TiposHuacalesController(Contexto contexto)
        {
            _contexto = contexto;
        }

        // GET: api/TiposHuacales
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TiposHuacalesDto>>> Get()
        {
            var tipos = await _contexto.TiposHuacales
                .AsNoTracking()
                .Select(t => new TiposHuacalesDto
                {
                    TipoId = t.TipoId,
                    Descripcion = t.Descripcion,
                    Existencia = t.Existencia
                })
                .ToListAsync();

            return Ok(tipos);
        }

        // GET api/TiposHuacales/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TiposHuacalesDto>> Get(int id)
        {
            var tipo = await _contexto.TiposHuacales
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.TipoId == id);

            if (tipo == null)
                return NotFound();

            var dto = new TiposHuacalesDto
            {
                TipoId = tipo.TipoId,
                Descripcion = tipo.Descripcion,
                Existencia = tipo.Existencia
            };

            return Ok(dto);
        }

        // POST api/TiposHuacales
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] TiposHuacalesDto dto)
        {
            var nuevo = new TiposHuacales
            {
                Descripcion = dto.Descripcion,
                Existencia = dto.Existencia
            };

            _contexto.TiposHuacales.Add(nuevo);
            await _contexto.SaveChangesAsync();

            return Ok(nuevo);
        }

        // PUT api/TiposHuacales/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] TiposHuacalesDto dto)
        {
            var tipo = await _contexto.TiposHuacales.FindAsync(id);

            if (tipo == null)
                return NotFound();

            tipo.Descripcion = dto.Descripcion;
            tipo.Existencia = dto.Existencia;

            _contexto.TiposHuacales.Update(tipo);
            await _contexto.SaveChangesAsync();

            return Ok();
        }

        // DELETE api/TiposHuacales/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var tipo = await _contexto.TiposHuacales.FindAsync(id);

            if (tipo == null)
                return NotFound();

            _contexto.TiposHuacales.Remove(tipo);
            await _contexto.SaveChangesAsync();

            return Ok();
        }
    }
}
