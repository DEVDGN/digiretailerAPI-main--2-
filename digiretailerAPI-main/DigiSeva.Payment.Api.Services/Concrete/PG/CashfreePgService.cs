using DigiSeva.Payment.Api.Database.Interfaces;
using DigiSeva.Payment.Api.Models.Account;
using DigiSeva.Payment.Api.Models.AppSettings;
using DigiSeva.Payment.Api.Models.PG;
using DigiSeva.Payment.Api.Models.PG.Cashfree;
using DigiSeva.Payment.Api.Models.Wallet;
using DigiSeva.Payment.Api.Services.Concrete.Http.HttpClientProvider;
using DigiSeva.Payment.Api.Services.Interfaces;
using DigiSeva.Payment.Api.Services.Interfaces.Http;
using DigiSeva.Payment.Api.Services.Interfaces.PG;
using Newtonsoft.Json;

namespace DigiSeva.Payment.Api.Services.Concrete.PG;

public class CashfreePgService(
    IWalletDbServices walletDbServices,
    IUserService userService,
    IHttpContextHelper _httpContextHelper,
    IHttpServiceFactory<CashfreePgHttpClientProvider> httpServiceFactory,
    CashfreeConfig cashfreeConfig,
    ILoggingService loggingService,
    IProcessBillPayOrTransferService processBillPayOrTransferService
) : ICashfreePgService
{
    private readonly IWalletDbServices _walletDbServices = walletDbServices;
    private readonly IUserService _userService = userService;
    private SessionDataModel UserData => _httpContextHelper?.UserData;
    private readonly IHttpService _httpService = httpServiceFactory.GetHttpService();
    private readonly CashfreeConfig _cashfreeConfig = cashfreeConfig;
    private readonly ILoggingService _loggingService = loggingService;

    public async Task<InitiatePaymentBaseResponse> InitiatePayment(InitiatePaymentBaseRequest request)
    {
        if (request.Name.Length < 1)
        {
            throw new Exception("Invalid name");
        }

        string orderId = GenerateOrderId();
        var payload = new CashfreeInitiatePaymentPayload
        {
            OrderId = orderId,
            OrderAmount = request.Amount,
            OrderCurrency = "INR",
            CustomerDetails = new CustomerDetails
            {
                CustomerEmail = request.Email,
                CustomerId = request.UserCode,
                CustomerName = request.Name,
                CustomerPhone = request.Mobile
            },
            OrderMeta = new OrderMeta
            {
                PaymentMethods = "",
                ReturnUrl = _cashfreeConfig.RedirectUrl,
                NotifyUrl = _cashfreeConfig.NotifyUrl
            }
        };

        _loggingService.WriteLogToFile("CashfreeFtPgService-InitiatePayment-REQ", JsonConvert.SerializeObject(payload));

        var clientResult = await _httpService.PostAsync<CashfreeInitiatePaymentPayload, CashfreeInitiatePaymentResponse>(_cashfreeConfig.PaymentEndpoint, payload);

        _loggingService.WriteLogToFile("CashfreeFtPgService-InitiatePayment-RES", JsonConvert.SerializeObject(clientResult));

        if (clientResult != null && clientResult.OrderStatus == "ACTIVE" && !string.IsNullOrWhiteSpace(clientResult.PaymentSessionId))
        {
            var result = await AssignAndInsert(request, payload.OrderId, clientResult.PaymentSessionId);
            return new InitiatePaymentBaseResponse
            {
                TopupId = result.TopupId ?? 0,
                OrderId = payload.OrderId,
                CheckoutUrl = _cashfreeConfig.RedirectUrl + "?redirect=" + result.InitiateId.ToString(),
            };
        }
        return null;
    }

    private string GenerateOrderId()
    {
        Random random = new Random();
        int number = random.Next(1000000, 9999999); // 7-digit number
        return "ORD" + number;
    }

    private async Task<PgRequestModel> AssignAndInsert(InitiatePaymentBaseRequest request, string orderId, string checkoutUrl)
    {
        try
        {
            Guid initiateId = Guid.NewGuid();
            var partnerTopupAddModel = new PgRequestModel
            {
                PartnerId = request.PartnerId != null ? request.PartnerId ?? 0 : UserData.UserId,
                ParentId = 0,
                TopupType = "C",
                Amount = (decimal)request.Amount,
                Topupmode = 5,
                Remarks = "CashfreeFT Payment Gateway",
                DepBankBranch = request.Email + "/" + request.Mobile,
                DepositeDate = DateTime.Today.ToString("dd/MM/yyyy"),
                Status = "P",
                UserBy = UserData.Usercode,
                ServiceId = _cashfreeConfig.ServiceId,
                TranRef = "",
                OrderId = orderId,
                InitiateId = initiateId,
                PaymentLink = checkoutUrl,
                RedirectUri = request.RedirectUri,

            };
            long TopupId = await _walletDbServices.PartnerTopupRequest(partnerTopupAddModel);
            partnerTopupAddModel.TopupId = TopupId;
            return partnerTopupAddModel;
        }
        catch (Exception)
        {
            throw;
        }
    }


    public async Task TxnNotify(CashfreeWebhookVM txnDetails)
    {
        //-----------Validate Topup details--------------
        var topRequest = new PartnerTopupFilterRequest
        {
            OrderId = txnDetails.Data.Order.OrderId,
            AgencyId = _cashfreeConfig.AgencyId,
            Status = "P"
        };

        var topupDetails = (await _walletDbServices.GetPartnerTopupAsync(topRequest)).FirstOrDefault();
        if (topupDetails != null)
        {
            if (topupDetails.Amount == Convert.ToDecimal(txnDetails.Data.Order.OrderAmount))
            {
                string status = "";
                CashfreeTxnStatus txnStatus = (CashfreeTxnStatus)Enum.Parse(typeof(CashfreeTxnStatus), txnDetails.Data.Payment.PaymentStatus);

                switch (txnStatus)
                {
                    case CashfreeTxnStatus.SUCCESS:
                        status = "A";
                        break;
                    case CashfreeTxnStatus.PENDING:
                    case CashfreeTxnStatus.FLAGGED:
                        status = "P";
                        break;
                    default:
                        status = "X";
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

                var partnerTopupAutoUpdateModel = new PartnerTopupAutoUpdateModel()
                {
                    TopupId = topupDetails.TopupId,
                    Amount = topupDetails.Amount,
                    TopupMode = 5,
                    BeneAccount = txnDetails.Data.Payment.PaymentMethod.Card.CardNumber,
                    DepositeBank = "",
                    TranRef = Convert.ToString(txnDetails.Data.Payment.CfPaymentId),
                    BankTxnNo = txnDetails.Data.Payment.BankReference,
                    Remarks = txnDetails.Data.Payment.PaymentMessage,
                    Status = status,
                    BeneBankName = bankString,
                    DepositeDate = DateTime.Now.ToString("dd/MM/yyyy"),
                    UserBy = "AUTO",
                    Action = "U"
                };

                await _walletDbServices.PartnerTopupAutoUpdate(partnerTopupAutoUpdateModel);
                _loggingService.WriteLogToFile("CashfreeFtPgService-TxnNotify", "Transaction Updated");

                //Process Fasttag Recharge
                await processBillPayOrTransferService.ProcessTransaction(topupDetails.TopupId, status);
            }
            else
            {
                _loggingService.WriteLogToFile("CashfreeFtPgService-TxnNotify", $"Requested Amount - {txnDetails.Data.Order.OrderAmount} doesn't match with Topup-{topupDetails.TopupId}");
            }
        }
        else
        {
            _loggingService.WriteLogToFile("CashfreeFtPgService-TxnNotify", $"Requested order - {txnDetails.Data.Order.OrderId} doesn't exist");
        }
    }

}
