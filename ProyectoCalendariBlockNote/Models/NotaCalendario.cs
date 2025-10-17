using System;
using System.Collections.Generic;

namespace ProyectoCalendariBlockNote.Models;

public partial class NotaCalendario
{
    public int Id { get; set; }

    public string Nota { get; set; } = null!;

    public DateOnly FechaEstimada { get; set; }

    public DateOnly Fecha { get; set; }

    public int UsuarioId { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;
}
