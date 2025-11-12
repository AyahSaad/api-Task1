using System.ComponentModel.DataAnnotations;

namespace Task1Api.DTOS
{
    public class CreateProduct
    {
        [Required, MinLength(3)]
        public string Name { get; set; }
        public string? Description { get; set; }
        [Required]
        public int CategoryId { get; set; }  
    }
}
