namespace SmartBook.Application.DTOs.Ventas
{
    public class CreateVentaDto
    {
        public int ClienteId { get; set; }
        public string Observaciones { get; set; } = string.Empty;

        public List<CreateVentaItemDto> Items { get; set; } = new();
    }
}
