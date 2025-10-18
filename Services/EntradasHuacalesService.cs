using System.Linq.Expressions;
using GestionHuacales.DAL;
using GestionHuacales.Dto;
using GestionHuacales.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionHuacales.Services
{
    public class EntradasHuacalesService
    {
        private readonly Contexto _contexto;

        public EntradasHuacalesService(Contexto contexto)
        {
            _contexto = contexto;
        }

        public async Task<bool> Guardar(EntradasHuacales entrada)
        {
            if (!await Existe(entrada.IdEntrada))
                return await Insertar(entrada);
            else
                return await Modificar(entrada);
        }

        private async Task<bool> Existe(int id)
        {
            return await _contexto.EntradasHuacales.AnyAsync(e => e.IdEntrada == id);
        }

        private async Task<bool> Insertar(EntradasHuacales entrada)
        {
            _contexto.EntradasHuacales.Add(entrada);
            await AfectarEntradasHuacales(entrada.EntradasHuacalesDetalles.ToArray(), TipoOperacion.Suma);
            return await _contexto.SaveChangesAsync() > 0;
        }

        private async Task<bool> Modificar(EntradasHuacales entrada)
        {
            var anterior = await _contexto.EntradasHuacales
                .Include(e => e.EntradasHuacalesDetalles)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.IdEntrada == entrada.IdEntrada);

            if (anterior == null) return false;

            await AfectarEntradasHuacales(anterior.EntradasHuacalesDetalles.ToArray(), TipoOperacion.Resta);
            await AfectarEntradasHuacales(entrada.EntradasHuacalesDetalles.ToArray(), TipoOperacion.Suma);

            _contexto.EntradasHuacales.Update(entrada);
            return await _contexto.SaveChangesAsync() > 0;
        }

        public async Task<EntradasHuacales?> Buscar(int id)
        {
            return await _contexto.EntradasHuacales
                .Include(e => e.EntradasHuacalesDetalles)
                .ThenInclude(d => d.TipoHuacal)
                .FirstOrDefaultAsync(e => e.IdEntrada == id);
        }

        public async Task<bool> Eliminar(int id)
        {
            var entrada = await _contexto.EntradasHuacales
                .Include(e => e.EntradasHuacalesDetalles)
                .FirstOrDefaultAsync(e => e.IdEntrada == id);

            if (entrada == null) return false;

            await AfectarEntradasHuacales(entrada.EntradasHuacalesDetalles.ToArray(), TipoOperacion.Resta);

            _contexto.EntradasHuacalesDetalles.RemoveRange(entrada.EntradasHuacalesDetalles);
            _contexto.EntradasHuacales.Remove(entrada);

            return await _contexto.SaveChangesAsync() > 0;
        }

        public async Task<EntradasHuacalesDto[]> Listar(Expression<Func<EntradasHuacales, bool>> criterio)
        {
            return await _contexto.EntradasHuacales
                .Where(criterio)
                .Select(h => new EntradasHuacalesDto
                {
                    NombreCliente = h.NombreCliente
                })
                .ToArrayAsync();
        }

        private async Task AfectarEntradasHuacales(EntradasHuacalesDetalles[] detalle, TipoOperacion tipo)
        {
            foreach (var item in detalle)
            {
                var tipoHuacal = await _contexto.TiposHuacales.SingleAsync(t => t.TipoId == item.TipoId);

                if (tipo == TipoOperacion.Suma)
                    tipoHuacal.Existencia += item.Cantidad;
                else
                    tipoHuacal.Existencia -= item.Cantidad;
            }

            await _contexto.SaveChangesAsync();
        }

        public enum TipoOperacion
        {
            Suma = 1,
            Resta = 2
        }

        public async Task<List<TiposHuacales>> ListarTiposHuacales()
        {
            return await _contexto.TiposHuacales.AsNoTracking().ToListAsync();
        }
    }
}
