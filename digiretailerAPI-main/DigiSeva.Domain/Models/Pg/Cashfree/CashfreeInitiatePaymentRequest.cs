namespace DigiSeva.Domain.Models.Pg.Cashfree
{
    public class CashfreeInitiatePaymentRequest
    {
        public long PartnerId { get; set; }
        public float Amount { get; set; }
        public string FirstName { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public string? UserBy { get; set; }
        public string? TranVia { get; set; }
        public string? OrderId { get; set; }
        public long TopupId { get; set; }
        public string? TranRef { get; set; }
    }
}
