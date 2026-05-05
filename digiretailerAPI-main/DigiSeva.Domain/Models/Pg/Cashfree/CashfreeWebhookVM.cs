using Newtonsoft.Json;

namespace DigiSeva.Domain.Models.Pg.Cashfree
{
    public class CashfreeWebhookVM
    {
        [JsonProperty("data")]
        public CashfreeData? Data { get; set; }

        [JsonProperty("event_time")]
        public DateTime EventTime { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }
    }
    public class Card
    {
        [JsonProperty("channel")]
        public object? Channel { get; set; }

        [JsonProperty("card_number")]
        public string? CardNumber { get; set; }

        [JsonProperty("card_network")]
        public string? CardNetwork { get; set; }

        [JsonProperty("card_type")]
        public string? CardType { get; set; }

        [JsonProperty("card_sub_type")]
        public string? CardSubType { get; set; }

        [JsonProperty("card_country")]
        public string? CardCountry { get; set; }

        [JsonProperty("card_bank_name")]
        public string? CardBankName { get; set; }

        [JsonProperty("card_network_reference_id")]
        public object? CardNetworkReferenceId { get; set; }
    }

    public class CashfreeCustomerDetails
    {
        [JsonProperty("customer_name")]
        public string? CustomerName { get; set; }

        [JsonProperty("customer_id")]
        public string? CustomerId { get; set; }

        [JsonProperty("customer_email")]
        public string? CustomerEmail { get; set; }

        [JsonProperty("customer_phone")]
        public string? CustomerPhone { get; set; }
    }

    public class CashfreeData
    {
        [JsonProperty("order")]
        public Order? Order { get; set; }

        [JsonProperty("payment")]
        public Payment? Payment { get; set; }

        [JsonProperty("customer_details")]
        public CashfreeCustomerDetails? CustomerDetails { get; set; }

        [JsonProperty("payment_gateway_details")]
        public PaymentGatewayDetails? PaymentGatewayDetails { get; set; }

        [JsonProperty("payment_offers")]
        public object? PaymentOffers { get; set; }

        [JsonProperty("terminal_details")]
        public object? TerminalDetails { get; set; }
    }

    public class Order
    {
        [JsonProperty("order_id")]
        public string? OrderId { get; set; }

        [JsonProperty("order_amount")]
        public float OrderAmount { get; set; }

        [JsonProperty("order_currency")]
        public string? OrderCurrency { get; set; }

        //[JsonProperty("order_tags")]
        //public object? OrderTags { get; set; }
    }

    public class Payment
    {
        [JsonProperty("cf_payment_id")]
        public string? CfPaymentId { get; set; }

        [JsonProperty("payment_status")]
        public string? PaymentStatus { get; set; }

        [JsonProperty("payment_amount")]
        public float PaymentAmount { get; set; }

        [JsonProperty("payment_currency")]
        public string? PaymentCurrency { get; set; }

        [JsonProperty("payment_message")]
        public string? PaymentMessage { get; set; }

        [JsonProperty("payment_time")]
        public DateTime? PaymentTime { get; set; }

        [JsonProperty("bank_reference")]
        public string? BankReference { get; set; }

        [JsonProperty("auth_id")]
        public string? AuthId { get; set; }

        [JsonProperty("payment_method")]
        public PaymentMethod? PaymentMethod { get; set; }

        [JsonProperty("payment_group")]
        public string? PaymentGroup { get; set; }

        [JsonProperty("international_payment")]
        public InternationalPayment? InternationalPayment { get; set; }

        [JsonProperty("payment_surcharge")]
        public object? PaymentSurcharge { get; set; }
    }

    public class InternationalPayment
    {
        [JsonProperty("international")]
        public bool International { get; set; }
    }

    public class PaymentGatewayDetails
    {
        [JsonProperty("gateway_name")]
        public string? GatewayName { get; set; }

        [JsonProperty("gateway_order_id")]
        public object? GatewayOrderId { get; set; }

        [JsonProperty("gateway_payment_id")]
        public object? GatewayPaymentId { get; set; }

        [JsonProperty("gateway_status_code")]
        public object? GatewayStatusCode { get; set; }

        [JsonProperty("gateway_order_reference_id")]
        public object? GatewayOrderReferenceId { get; set; }

        [JsonProperty("gateway_settlement")]
        public string? GatewaySettlement { get; set; }

        [JsonProperty("gateway_reference_name")]
        public object? GatewayReferenceName { get; set; }
    }

    public class PaymentMethod
    {
        [JsonProperty("card")]
        public Card? Card { get; set; }
    }

    public class SplitAddress
    {
        [JsonProperty("country")]
        public string? Country { get; set; }

        [JsonProperty("dist")]
        public string? Dist { get; set; }

        [JsonProperty("house")]
        public string? House { get; set; }

        [JsonProperty("landmark")]
        public string? Landmark { get; set; }

        [JsonProperty("pincode")]
        public string? Pincode { get; set; }

        [JsonProperty("po")]
        public string? Po { get; set; }

        [JsonProperty("state")]
        public string? State { get; set; }

        [JsonProperty("street")]
        public string? Street { get; set; }

        [JsonProperty("subdist")]
        public string? Subdist { get; set; }

        [JsonProperty("vtc")]
        public string? Vtc { get; set; }
    }

    public class DigilockerResponse
    {
        [JsonProperty("reference_id")]
        public long? ReferenceId { get; set; }

        [JsonProperty("verification_id")]
        public string? VerificationId { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        [JsonProperty("uid")]
        public string? Uid { get; set; }

        [JsonProperty("care_of")]
        public string? CareOf { get; set; }

        [JsonProperty("dob")]
        public string? Dob { get; set; }

        [JsonProperty("gender")]
        public string? Gender { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("photo_link")]
        public string? PhotoLink { get; set; }

        [JsonProperty("split_address")]
        public SplitAddress? SplitAddress { get; set; }

        [JsonProperty("year_of_birth")]
        public int? YearOfBirth { get; set; }

        [JsonProperty("xml_file")]
        public string? XmlFile { get; set; }

        [JsonProperty("message")]
        public string? Message { get; set; }
    }

    public class TxnNotifyResponse
    {
        [JsonProperty("payment")]
        public CashfreeData? Payment { get; set; }

        [JsonProperty("digilocker", NullValueHandling = NullValueHandling.Ignore)]
        public DigilockerResponse? DigiLocker { get; set; }

        [JsonProperty("message", NullValueHandling = NullValueHandling.Ignore)]
        public string? Message { get; set; }
    }

    public class CreateDigilockerUrlRequest
    {
        [JsonProperty("customer_id")]
        public string? CustomerId { get; set; }

        [JsonProperty("mobile")]
        public string? Mobile { get; set; }

        [JsonProperty("verification_name")]
        public string? VerificationName { get; set; }
    }
}
