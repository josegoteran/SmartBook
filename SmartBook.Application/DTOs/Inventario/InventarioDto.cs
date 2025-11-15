using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Application.DTOs.Inventario
{
    public class InventarioDto
    {
        public string Nivel { get; set; } = default!;
        public string NombreLibro { get; set; } = default!;
        public int CantidadComprada { get; set; }
        public int CantidadVendida { get; set; }
        public int CantidadFisico { get; set; }
        public string LoteCodigo { get; set; } = default!;
    }
}
