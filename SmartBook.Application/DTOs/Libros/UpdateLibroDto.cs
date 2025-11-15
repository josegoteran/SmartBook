using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Application.DTOs.Libros
{
    public class UpdateLibroDto
    {
        public string Nombre { get; set; } = default!;
        public string Nivel { get; set; } = default!;
        public int Tipo { get; set; }
        public string Editorial { get; set; } = default!;
        public string Edicion { get; set; } = default!;
    }
}
