using System.ComponentModel.DataAnnotations;

namespace Task1Api.DTOS
{
    public class CreateCategory
    {
        [MinLength(5)]
        [Required]
        public string Name { get; set; }
    }
}
