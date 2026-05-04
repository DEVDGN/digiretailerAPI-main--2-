namespace DigiSeva.Domain.Models.Pg.Cashfree
{
    public class CashfreeConfig
    {
        public string ClientId { get; set; }
        public string Secret { get; set; }
        public string Vesrion { get; set; }
        public string BaseUrl { get; set; }
        public string PaymentEndpoint { get; set; }
        public string RedirectUrl { get; set; }
        public int AgencyId { get; set; }
        public int ServiceId { get; set; }
        public string NotifyUrl { get; set; }
        public string DigilockerUrl { get; set; }
    }
}
