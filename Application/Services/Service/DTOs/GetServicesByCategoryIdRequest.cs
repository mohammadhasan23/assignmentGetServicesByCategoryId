namespace Application.Services.Service.DTOs
{
    public class GetServicesByCategoryIdRequest
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string? Image { get; set; }
    }
}
