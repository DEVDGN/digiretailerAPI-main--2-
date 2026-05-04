using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace DigiSeva.Payment.Api.Models.PG.Cashfree;

public class CashfreeInitiatePaymentResponse
{
    [JsonPropertyName("cart_details")]
    public object CartDetails { get; set; }

    [JsonPropertyName("cf_order_id")]
    public string CfOrderId { get; set; }

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("customer_details")]
    public CustomerDetails CustomerDetails { get; set; }

    [JsonPropertyName("entity")]
    public string Entity { get; set; }

    [JsonPropertyName("order_amount")]
    public double OrderAmount { get; set; }

    [JsonPropertyName("order_currency")]
    public string OrderCurrency { get; set; }

    [JsonPropertyName("order_expiry_time")]
    public DateTime OrderExpiryTime { get; set; }

    [JsonPropertyName("order_id")]
    public string OrderId { get; set; }

    [JsonPropertyName("order_meta")]
    public OrderMeta OrderMeta { get; set; }

    [JsonPropertyName("order_note")]
    public object OrderNote { get; set; }

    [JsonPropertyName("order_splits")]
    public List<object> OrderSplits { get; set; }

    [JsonPropertyName("order_status")]
    public string OrderStatus { get; set; }

    [JsonPropertyName("order_tags")]
    public object OrderTags { get; set; }

    [JsonPropertyName("payment_session_id")]
    public string PaymentSessionId { get; set; }

    [JsonPropertyName("terminal_data")]
    public object TerminalData { get; set; }
}

public class CustomerDetails
{
    [JsonPropertyName("customer_id")]
    public string CustomerId { get; set; }

    [JsonPropertyName("customer_name")]
    public string CustomerName { get; set; }

    [JsonPropertyName("customer_email")]
    public string CustomerEmail { get; set; }

    [JsonPropertyName("customer_phone")]
    public string CustomerPhone { get; set; }

    [JsonPropertyName("customer_uid")]
    public object CustomerUid { get; set; }
}

public class OrderMeta
{
    [JsonPropertyName("return_url")]
    public string ReturnUrl { get; set; }

    [JsonPropertyName("notify_url")]
    public string NotifyUrl { get; set; }

    [JsonPropertyName("payment_methods")]
    public object PaymentMethods { get; set; }
}
