namespace ProyectoCalendariBlockNote.Models.DTO
{
    public class NotaDTO
    {

        public string Nota { get; set; } = null!;

        public DateOnly FechaEstimada { get; set; }

        public int UsuarioId { get; set; }



    }
}
