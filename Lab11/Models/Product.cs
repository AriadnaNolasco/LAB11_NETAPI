using System.ComponentModel.DataAnnotations;

namespace Lab11.Models
{
    public class Product
    {
        [Key]
        public int IdProduct { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int Active { get; set; } = 1;
    }
}
