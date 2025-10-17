using System;
using System.Collections.Generic;

namespace ProyectoCalendariBlockNote.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string Nombres { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Clave { get; set; } = null!;

    public virtual ICollection<NotaCalendario> NotaCalendarios { get; set; } = new List<NotaCalendario>();
}
