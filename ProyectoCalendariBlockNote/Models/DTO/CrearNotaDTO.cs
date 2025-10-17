namespace ProyectoCalendariBlockNote.Models.DTO
{
    public class CrearNotaDTO
    {
        public string Nota { get; set; } = null!;

        public DateOnly FechaEstimada { get; set; }


        public int UsuarioId { get; set; }
    }
}
