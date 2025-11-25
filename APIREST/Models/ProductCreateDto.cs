namespace APIREST.Models
{
    public class ProductCreateDto
    {
        

        public string Name { get; set; } = default!;

      
        public string? Description { get; set; }

       
        public decimal Price { get; set; }

        public string Category { get; set; } = default!;
    }
}
