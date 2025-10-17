using ProyectoCalendariBlockNote.Models.DTO;

namespace ProyectoCalendariBlockNote.Servicios
{
    public interface INotaService
    {

        public Task<List<NotaDTO>> ListarNotas();
        public Task<bool> CrearNota(CrearNotaDTO dto);
        public Task<List<NotaDTO>> BuscarNota(DateOnly fecha);
        public Task<bool> EliminarNota(int id);


    }
}
