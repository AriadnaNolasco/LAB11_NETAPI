using System.ComponentModel.DataAnnotations;

namespace Lab11.Models
{
    public class Invoice
    {
        [Key]
        public int IdInvoice { get; set; }

        public DateTime Date { get; set; }

        public string InvoiceNumber { get; set; }

        public decimal Total { get; set; }

        public int CustomerId { get; set; }

        public Customer Customer { get; set; }

        public int Active { get; set; } = 1;
    }
}
