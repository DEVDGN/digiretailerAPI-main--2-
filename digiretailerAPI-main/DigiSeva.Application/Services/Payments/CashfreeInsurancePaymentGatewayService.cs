using DigiSeva.Api.Infrastructure.Clients.HttpFactory;
using DigiSeva.Application.Interface.Payments;
using DigiSeva.Domain.Config;
using DigiSeva.Domain.Constant;
using DigiSeva.Domain.Models.Common;
using DigiSeva.Domain.Models.Payments;
using DigiSeva.Domain.Models.Pg.Cashfree;
using DigiSeva.Infrastructure.Clients.HttpClientProvider.Pg;
using DigiSeva.Shared.Lib;
using Newtonsoft.Json;

namespace DigiSeva.Application.Services.Payments;

public class CashfreeInsurancePaymentGatewayService : IPaymentGatewayService
{
    private readonly AppConfig _appConfig;
    private readonly CashfreeInsuranceConfig _cashfreeConfig;
    private readonly IHttpService _httpService;
    public CashfreeInsurancePaymentGatewayService(
        AppConfig appConfig,
        CashfreeInsuranceConfig cashfreeConfig,
        IHttpServiceFactory<CashfreeInsurancePgHttpClientProvider> httpServiceFactory
        )
    {
        _appConfig = appConfig;
        _cashfreeConfig = cashfreeConfig;
        _httpService = httpServiceFactory.GetHttpService();

    }

    public async Task<ResponseModel<InitiatePaymentGatewayResponse>> InitiatePaymentAsync(InitiatePaymentRequest initiatePaymentRequest)
    {
        string orderId = GenerateOrderId();
        var payload = new CashfreeInitiatePaymentPayload
        {
            OrderId = orderId,
            OrderAmount = initiatePaymentRequest.Amount,
            OrderCurrency = "INR",
            CustomerDetails = new CustomerDetails
            {
                CustomerEmail = initiatePaymentRequest.Email,
                CustomerId = initiatePaymentRequest.PartnerId.ToString(),
                CustomerName = initiatePaymentRequest.FirstName,
                CustomerPhone = initiatePaymentRequest.Mobile
            },
            OrderMeta = new OrderMeta
            {
                PaymentMethods = "",
                ReturnUrl = _cashfreeConfig.RedirectUrl,
                NotifyUrl = _cashfreeConfig.NotifyUrl
            }
        };

        Globals.LogError(JsonConvert.SerializeObject(payload), "CashfreeInsurancePaymentGatewayService:InitiatePaymentAsync-REQ", "", _appConfig.APILogFileName);
        var result = await _httpService.PostAsync<CashfreeInitiatePaymentPayload, CashfreeInitiatePaymentResponse>(_cashfreeConfig.PaymentEndpoint, payload);
        Globals.LogError(JsonConvert.SerializeObject(result), "CashfreeInsurancePaymentGatewayService:InitiatePaymentAsync-RES", "", _appConfig.APILogFileName);

        var response = new ResponseModel<InitiatePaymentGatewayResponse>();
        if (result != null && result.OrderStatus == "ACTIVE" && !string.IsNullOrWhiteSpace(result.PaymentSessionId))
        {
            response.Status = true;
            response.Data = new InitiatePaymentGatewayResponse
            {
                CheckoutUrl = result.PaymentSessionId,
                OrderId = orderId
            };
        }
        return response;
    }

    public async Task<PaymentTransactionDetails> TxnNotify(string payload)
    {
        try
        {
            var txnDetails = JsonConvert.DeserializeObject<CashfreeWebhookVM>(payload);
            if (txnDetails != null)
            {
                PgTxnStatus status= PgTxnStatus.NONE;
                CashfreeTxnStatus txnStatus = (CashfreeTxnStatus)Enum.Parse(typeof(CashfreeTxnStatus), txnDetails.Data.Payment.PaymentStatus);

                switch (txnStatus)
                {
                    case CashfreeTxnStatus.SUCCESS:
                        status = PgTxnStatus.APPROVED;
                        break;
                    case CashfreeTxnStatus.PENDING:
                    case CashfreeTxnStatus.FLAGGED:
                        status = PgTxnStatus.PENDING;
                        break;
                    default:
                        status = PgTxnStatus.FAILED;
                        break;
                }

                string bankString = string.Empty;

                if (txnDetails.Data.Payment.PaymentMethod.Card.CardSubType == "B" || txnDetails.Data.Payment.PaymentMethod.Card.CardSubType == "C")
                {
                    bankString = txnDetails.Data.Payment.PaymentMethod.Card.CardBankName + "/" + "Corporate " + txnDetails.Data.Payment.PaymentMethod.Card.CardNetwork + "/" + txnDetails.Data.Payment.PaymentMethod.Card.CardType;
                }
                else
                {
                    bankString = txnDetails.Data.Payment.PaymentMethod.Card.CardBankName + "/" + txnDetails.Data.Payment.PaymentMethod.Card.CardNetwork + "/" + txnDetails.Data.Payment.PaymentMethod.Card.CardType;
                }

                return new PaymentTransactionDetails
                {
                    AgencyId = _cashfreeConfig.AgencyId,
                    Amount = Convert.ToDecimal(txnDetails.Data.Order.OrderAmount),
                    BankTxnId = txnDetails.Data.Payment.BankReference,
                    OrderId = txnDetails.Data.Order.OrderId,
                    TxnId = Convert.ToString(txnDetails.Data.Payment.CfPaymentId),
                    Status = status,
                    Remark = txnDetails.Data.Payment.PaymentMessage,
                    MaskCard = txnDetails.Data.Payment.PaymentMethod.Card.CardNumber,
                    CardDetails = bankString
                };
            }
            else
            {
                Globals.LogError("Unable to Parse payload", "CashfreeInsurancePaymentGatewayService:TxnNotify-Error", "", _appConfig.APILogFileName);
                throw new Exception("Unable to Parse payload");
            }
        }
        catch (Exception ex)
        {
            Globals.LogError(ex.Message, "CashfreeInsurancePaymentGatewayService:TxnNotify-Error", "", _appConfig.APILogFileName);
            throw new Exception("Error while processing transaction notification", ex);
        }
    }

    private string GenerateOrderId()
    {
        Random random = new Random();
        int number = random.Next(1000000, 9999999); // 7-digit number
        return "ORD" + number;
    }

    public Task<PaymentTransactionDetails> GetStatusAsync(ServiceConfig service, string orderId)
    {
        throw new NotImplementedException();
    }
}
