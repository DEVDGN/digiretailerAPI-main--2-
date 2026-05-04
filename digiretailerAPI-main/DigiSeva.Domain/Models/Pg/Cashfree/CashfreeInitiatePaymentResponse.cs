using Newtonsoft.Json;

namespace DigiSeva.Domain.Models.Pg.Cashfree
{
    public class CashfreeInitiatePaymentResponse
    {
        [JsonProperty("cart_details")]
        public object CartDetails { get; set; }

        [JsonProperty("cf_order_id")]
        public string CfOrderId { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("customer_details")]
        public CustomerDetails CustomerDetails { get; set; }

        [JsonProperty("entity")]
        public string Entity { get; set; }

        [JsonProperty("order_amount")]
        public double OrderAmount { get; set; }

        [JsonProperty("order_currency")]
        public string OrderCurrency { get; set; }

        [JsonProperty("order_expiry_time")]
        public DateTime OrderExpiryTime { get; set; }

        [JsonProperty("order_id")]
        public string OrderId { get; set; }

        [JsonProperty("order_meta")]
        public OrderMeta OrderMeta { get; set; }

        [JsonProperty("order_note")]
        public object OrderNote { get; set; }

        [JsonProperty("order_splits")]
        public List<object> OrderSplits { get; set; }

        [JsonProperty("order_status")]
        public string OrderStatus { get; set; }

        [JsonProperty("order_tags")]
        public object OrderTags { get; set; }

        [JsonProperty("payment_session_id")]
        public string PaymentSessionId { get; set; }

        [JsonProperty("terminal_data")]
        public object TerminalData { get; set; }
    }

    public class CustomerDetails
    {
        [JsonProperty("customer_id")]
        public string CustomerId { get; set; }

        [JsonProperty("customer_name")]
        public string CustomerName { get; set; }

        [JsonProperty("customer_email")]
        public string CustomerEmail { get; set; }

        [JsonProperty("customer_phone")]
        public string CustomerPhone { get; set; }

        [JsonProperty("customer_uid")]
        public object CustomerUid { get; set; }
    }

    public class OrderMeta
    {
        [JsonProperty("return_url")]
        public string ReturnUrl { get; set; }

        [JsonProperty("notify_url")]
        public string NotifyUrl { get; set; }

        [JsonProperty("payment_methods")]
        public object PaymentMethods { get; set; }
    }

}
