using GestionHuacales.DAL;
using GestionHuacales.Dto;
using GestionHuacales.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GestionHuacales.Services
{
    public class TiposHuacalesService
    {
        private readonly Contexto _contexto;

        public TiposHuacalesService(Contexto contexto)
        {
            _contexto = contexto;
        }

        private async Task<bool> Existe(int id)
        {
            return await _contexto.TiposHuacales.AnyAsync(t => t.TipoId == id);
        }

        public async Task<bool> Guardar(TiposHuacales tipo)
        {
            if (!await Existe(tipo.TipoId))
                return await Insertar(tipo);
            else
                return await Modificar(tipo);
        }

        private async Task<bool> Insertar(TiposHuacales tipo)
        {
            _contexto.TiposHuacales.Add(tipo);
            return await _contexto.SaveChangesAsync() > 0;
        }

        private async Task<bool> Modificar(TiposHuacales tipo)
        {
            _contexto.TiposHuacales.Update(tipo);
            return await _contexto.SaveChangesAsync() > 0;
        }

        public async Task<TiposHuacales?> Buscar(int id)
        {
            return await _contexto.TiposHuacales
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.TipoId == id);
        }

        public async Task<bool> Eliminar(int id)
        {
            var tipo = await _contexto.TiposHuacales.FindAsync(id);
            if (tipo == null)
                return false;

            _contexto.TiposHuacales.Remove(tipo);
            return await _contexto.SaveChangesAsync() > 0;
        }

        public async Task<TiposHuacalesDto[]> Listar(Expression<Func<TiposHuacales, bool>> criterio)
        {
            return await _contexto.TiposHuacales
                .Where(criterio)
                .Select(t => new TiposHuacalesDto
                {
                    TipoId = t.TipoId,
                    Descripcion = t.Descripcion,
                    Existencia = t.Existencia
                })
                .ToArrayAsync();
        }
    }
}
