using GestionHuacales.Dto;
using GestionHuacales.Models;
using GestionHuacales.Services;
using Microsoft.AspNetCore.Mvc;
using GestionHuacales.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

[Route("api/[controller]")]
[ApiController]
public class EntradasHuacalesController(EntradasHuacalesService EntradasHuacalesServices) : ControllerBase
{
    // GET: api/<EntradaHuacalesController>
    [HttpGet]
    public async Task<EntradasHuacalesDto[]> Get()
    {
        return await EntradasHuacalesServices.Listar(h => true);
    }

    // GET api/<EntradasHuacalesController>/5
    [HttpGet("{id}")]
    public async Task<ActionResult<EntradasHuacalesDto>> Get(int id)
    {
        var entrada = await EntradasHuacalesServices.Buscar(id);

        if (entrada == null)
            return NotFound();

        var dto = new EntradasHuacalesDto
        {
            NombreCliente = entrada.NombreCliente,
            Huacales = entrada.EntradasHuacalesDetalles.Select(h => new EntradasHuacalesDetallesDto
            {
                TipoId = h.TipoId,
                Cantidad = h.Cantidad,
                Precio = h.Precio
            }).ToArray()
        };

        return Ok(dto);
    }

    // POST api/<EntradaHuacalesController>
    [HttpPost]
    public async Task Post([FromBody] EntradasHuacalesDto entradaHuacales)
    {
        var huacales = new EntradasHuacales
        {
            Fecha = DateTime.Now,
            NombreCliente = entradaHuacales.NombreCliente,
            EntradasHuacalesDetalles = entradaHuacales.Huacales.Select(h => new EntradasHuacalesDetalles
            {
                TipoId = h.TipoId,
                Cantidad = h.Cantidad,
                Precio = h.Precio,
            }).ToArray()
        };
        await EntradasHuacalesServices.Guardar(huacales);
    }

    // PUT api/<EntradaHuacalesController>/5
    // PUT api/<EntradasHuacalesController>/5
    [HttpPut("{id}")]
    public async Task Put(int id, [FromBody] EntradasHuacalesDto entradaHuacales)
    {
        var huacales = new EntradasHuacales
        {
            IdEntrada = id,
            Fecha = DateTime.Now,
            NombreCliente = entradaHuacales.NombreCliente,
            EntradasHuacalesDetalles = entradaHuacales.Huacales.Select(h => new EntradasHuacalesDetalles
            {
                TipoId = h.TipoId,
                Cantidad = h.Cantidad,
                Precio = h.Precio
            }).ToArray()
        };

        await EntradasHuacalesServices.Guardar(huacales);
    }

    // DELETE api/<EntradasHuacalesController>/5
    [HttpDelete("{id}")]
    public async Task Delete(int id)
    {
        await EntradasHuacalesServices.Eliminar(id);
    }
}