using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace DigiSeva.Payment.Api.Models.PG.Cashfree;

public class CashfreeInitiatePaymentPayload
{
    [JsonPropertyName("order_id")]
    public string OrderId { get; set; }

    [JsonPropertyName("order_currency")]
    public string OrderCurrency { get; set; }

    [JsonPropertyName("order_amount")]
    public double OrderAmount { get; set; }

    [JsonPropertyName("customer_details")]
    public CustomerDetails CustomerDetails { get; set; }

    [JsonPropertyName("order_meta")]
    public OrderMeta OrderMeta { get; set; }
}
