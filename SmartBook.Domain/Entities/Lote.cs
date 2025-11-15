using SmartBook.Domain.Entities;

public class Lote
{
    public int Id { get; set; }
    public string Codigo { get; set; }
    public int LibroId { get; set; }
    public Libro Libro { get; set; }
    public int StockDisponible { get; set; }
    public DateTime FechaIngreso { get; set; }
}
