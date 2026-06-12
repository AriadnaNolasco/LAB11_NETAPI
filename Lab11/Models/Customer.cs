using System.ComponentModel.DataAnnotations;

namespace Lab11.Models
{
    public class Customer
    {
        [Key]
        public int IdCustomer { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string DocumentNumber { get; set; }

        public int Active { get; set; } = 1;
    }
}
