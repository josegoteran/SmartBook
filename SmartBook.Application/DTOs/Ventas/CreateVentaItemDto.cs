namespace SmartBook.Application.DTOs.Ventas
{
    public class CreateVentaItemDto
    {
        public int LibroId { get; set; }
        public int LoteId { get; set; }
        public int Cantidad { get; set; }
    }
}
