using Newtonsoft.Json;

namespace DigiSeva.Domain.Models.Pg.Cashfree
{
    public class CashfreeInitiatePaymentPayload
    {
        [JsonProperty("order_id")]
        public string OrderId { get; set; }

        [JsonProperty("order_currency")]
        public string OrderCurrency { get; set; }

        [JsonProperty("order_amount")]
        public double OrderAmount { get; set; }

        [JsonProperty("customer_details")]
        public CustomerDetails CustomerDetails { get; set; }

        [JsonProperty("order_meta")]
        public OrderMeta OrderMeta { get; set; }
    }
}
