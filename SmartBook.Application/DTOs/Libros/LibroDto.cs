using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Application.DTOs.Libros;

public class LibroDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = default!;
    public string Nivel { get; set; } = default!;
    public string Tipo { get; set; } = default!;
    public string Editorial { get; set; } = default!;
    public int Edicion { get; set; }
}
