using Microsoft.EntityFrameworkCore;
using ProyectoCalendariBlockNote.Models;
using ProyectoCalendariBlockNote.Models.DTO;

namespace ProyectoCalendariBlockNote.Servicios.ServiciosIMPL
{
    public class NotaServiceImpl : INotaService
    {

        private readonly MiCalendarioDbContext _db;

        public NotaServiceImpl(MiCalendarioDbContext db)
        {
            _db = db;
        }


        //https:/ /localhost:7141/api/Notas
        public async Task<List<NotaDTO>> ListarNotas()
        {
            return await _db.NotaCalendarios
            .Select(p => new NotaDTO
            {
                Nota = p.Nota,
                FechaEstimada = p.FechaEstimada,
                UsuarioId = p.UsuarioId
            }).ToListAsync();
        }


        //https:/ /localhost:7141/api/Notas
        public async Task<bool> CrearNota(CrearNotaDTO dto)
        {
            var nota = new NotaCalendario
            {
                Nota = dto.Nota,
                FechaEstimada = dto.FechaEstimada,
                UsuarioId = dto.UsuarioId
            };

            _db.NotaCalendarios.Add(nota);
            await _db.SaveChangesAsync();
            return true;
        }


        //https: //localhost:7141/api/Notas/buscarFecha?fecha=2025-10-05
        public async Task<List<NotaDTO>> BuscarNota(DateOnly fecha)
        {
            return await _db.NotaCalendarios
            .Where(n => n.FechaEstimada == fecha)
            .Select(n => new NotaDTO
            {
                Nota = n.Nota,
                FechaEstimada = n.FechaEstimada,
                UsuarioId = n.UsuarioId
            }).ToListAsync();
        }


        //https:// localhost:7141/api/Notas/2
        public async Task<bool> EliminarNota(int id)
        {
            var nota = await _db.NotaCalendarios.FindAsync(id);

            if (nota == null)
            {
                return false; // no existe
            }

            _db.NotaCalendarios.Remove(nota);
            await _db.SaveChangesAsync();
            return true;
        }


    }
}
