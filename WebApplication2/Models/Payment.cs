namespace WebApplication2.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public string? PaymentMethod { get; set; } // Cash - Visa - Wallet

        public bool IsPaid { get; set; }

        public DateTime PaymentDate { get; set; }
    }
}
