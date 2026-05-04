namespace DigiSeva.Payment.Api.Models.AppSettings
{
    public class CashfreeConfig
    {
        public const string SettingName = "CashfreeFtConfig";
        public string ClientId { get; set; }
        public string Secret { get; set; }
        public string Vesrion { get; set; }
        public string BaseUrl { get; set; }
        public string PaymentEndpoint { get; set; }
        public string RedirectUrl { get; set; }
        public int AgencyId { get; set; }
        public int ServiceId { get; set; }
        public string NotifyUrl { get; set; }
    }
}
