using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartBook.Domain.Entities
{
    public class Ingreso
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        [Required]
        public int LibroId { get; set; }

        [ForeignKey(nameof(LibroId))]
        public Libro Libro { get; set; } = default!;

        [Required]
        public int LoteId { get; set; }

        [ForeignKey(nameof(LoteId))]
        public Lote Lote { get; set; } = default!;

        [Required]
        public int Unidades { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorCompra { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorVentaPublico { get; set; }
    }
}

