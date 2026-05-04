using Newtonsoft.Json;

namespace DigiSeva.Domain.Models.Pg.Cashfree
{
    public class CashfreeOrderPaymentItem
    {
        [JsonProperty("cf_payment_id")]
        public string CfPaymentId { get; set; }

        [JsonProperty("order_id")]
        public string OrderId { get; set; }

        [JsonProperty("entity")]
        public string Entity { get; set; }

        [JsonProperty("payment_currency")]
        public string PaymentCurrency { get; set; }

        [JsonProperty("order_amount")]
        public decimal OrderAmount { get; set; }

        [JsonProperty("is_captured")]
        public bool IsCaptured { get; set; }

        [JsonProperty("payment_group")]
        public string PaymentGroup { get; set; }

        [JsonProperty("payment_amount")]
        public decimal PaymentAmount { get; set; }

        [JsonProperty("payment_time")]
        public string PaymentTime { get; set; }

        [JsonProperty("payment_completion_time")]
        public string PaymentCompletionTime { get; set; }

        [JsonProperty("payment_status")]
        public string PaymentStatus { get; set; }

        [JsonProperty("payment_message")]
        public string PaymentMessage { get; set; }

        [JsonProperty("bank_reference")]
        public string BankReference { get; set; }

        [JsonProperty("auth_id")]
        public string AuthId { get; set; }

        [JsonProperty("error_details")]
        public CashfreeErrorDetails ErrorDetails { get; set; }
    }

    public class CashfreeErrorDetails
    {
        [JsonProperty("error_code")]
        public string ErrorCode { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }

        [JsonProperty("error_reason")]
        public string ErrorReason { get; set; }

        [JsonProperty("error_source")]
        public string ErrorSource { get; set; }
    }
}
