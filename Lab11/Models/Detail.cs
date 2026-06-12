using System.ComponentModel.DataAnnotations;

namespace Lab11.Models
{
    public class Detail
    {
        [Key]
        public int IdDetail { get; set; }

        public int ProductId { get; set; }

        public Product Product { get; set; }

        public int InvoiceId { get; set; }

        public Invoice Invoice { get; set; }

        public int Amount { get; set; }

        public decimal Price { get; set; }

        public decimal SubTotal { get; set; }

        public int Active { get; set; } = 1;
    }
}
