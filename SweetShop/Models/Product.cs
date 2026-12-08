using System.ComponentModel.DataAnnotations;

namespace MVC_Intro.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public double Price { get; set; }

        public string? ImageUrl { get; set; }

        public string Category { get; set; }
    }
}
