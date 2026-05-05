using DigiSeva.Api.Infrastructure.Clients.HttpFactory;
using DigiSeva.Application.Interface.Pg;
using DigiSeva.Application.IRepository.Transaction;
using DigiSeva.Application.IRepository.User;
using DigiSeva.Application.IRepository.Wallet;
using DigiSeva.Domain.Config;
using DigiSeva.Domain.Models.Pg.Cashfree;
using DigiSeva.Domain.Models.User;
using DigiSeva.Domain.Models.Wallet;
using DigiSeva.Infrastructure.Clients.HttpClientProvider.Pg;
using DigiSeva.Shared.Lib;
using Newtonsoft.Json;

namespace DigiSeva.Application.Services.Pg
{
    public class CashfreePgService : ICashfreePgService
    {
        private readonly IHttpService _httpService;
        private readonly CashfreeConfig _cashfreeConfig;
        private readonly IUserRepo _userRepo;
        private readonly IPartnerTopupRepo _partnerTopupRepo;
        private readonly AppConfig _appConfig;

        public CashfreePgService(IHttpServiceFactory<CashfreePgHttpClientProvider> httpServiceFactory,
           CashfreeConfig cashfreeConfig,
           IPartnerTopupRepo partnerTopupRepo,
           IUserRepo userRepo,
           ITransactionRepo transactionRepo,
           AppConfig appConfig)
        {
            _httpService = httpServiceFactory.GetHttpService();
            _cashfreeConfig = cashfreeConfig;
            _partnerTopupRepo = partnerTopupRepo;
            _userRepo = userRepo;
            _appConfig = appConfig;
        }
        public async Task<CashfreeInitiatePaymentResponse> InitiatePayment(CashfreeInitiatePaymentRequest request)
        {
            if (!Globals.CheckInt(request.Amount.ToString()))
            {
                throw new Exception("Invalid transaction amount");
            }

            if (request.FirstName.Length < 1)
            {
                throw new Exception("Invalid name");
            }
            var userList = new UserListModel()
            {
                UserId = request.PartnerId,
                Status = "A",
                UserType = -1
            };
            IEnumerable<UserListResponseModel> userListResponseModel = await _userRepo.UserList(userList);
            if (userListResponseModel.Count() == 0)
            {
                throw new Exception("Invalid User login. Please re-login");
            }
            var user = userListResponseModel.First();

            string orderId = GenerateOrderId();
            var payload = new CashfreeInitiatePaymentPayload
            {
                OrderId = orderId,
                OrderAmount = request.Amount,
                OrderCurrency = "INR",
                CustomerDetails = new CustomerDetails
                {
                    CustomerEmail = request.Email,
                    CustomerId = user.UserCode,
                    CustomerName = request.FirstName,
                    CustomerPhone = request.Mobile
                },
                OrderMeta = new OrderMeta
                {
                    PaymentMethods = "",
                    ReturnUrl = _cashfreeConfig.RedirectUrl,
                    NotifyUrl = _cashfreeConfig.NotifyUrl
                }
            };

            var result = await _httpService.PostAsync<CashfreeInitiatePaymentPayload, CashfreeInitiatePaymentResponse>(_cashfreeConfig.PaymentEndpoint, payload);


            if (result != null && result.OrderStatus == "ACTIVE" && !string.IsNullOrWhiteSpace(result.PaymentSessionId))
            {
                request.OrderId = payload.OrderId;
                request.TranRef = result.CfOrderId.ToString();
                await AssignAndInsert(request);
            }
            return result;
        }

        public async Task<CashfreeInitiatePaymentResponse> CallHttpClient(CashfreeInitiatePaymentPayload payload)
        {
            var client = new HttpClient()
            {
                Timeout = TimeSpan.FromSeconds(180) // 3 minutes
            };
            var request = new HttpRequestMessage(HttpMethod.Post, _cashfreeConfig.BaseUrl + _cashfreeConfig.PaymentEndpoint);
            var content = new StringContent(JsonConvert.SerializeObject(payload), null, "application/json");
            request.Content = content;
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var stringjson = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<CashfreeInitiatePaymentResponse>(stringjson);

            return result;
        }

        private string GenerateOrderId()
        {
            Random random = new Random();
            int number = random.Next(1000000, 9999999); // 7-digit number
            return "ORD" + number;
        }

        private async Task<CashfreeInitiatePaymentRequest> AssignAndInsert(CashfreeInitiatePaymentRequest request)
        {
            try
            {
                var partnerTopupAddModel = new PartnerTopupAddModel()
                {
                    PartnerId = request.PartnerId,
                    ParentId = 0,
                    TopupType = "C",
                    Amount = (decimal)request.Amount,
                    Topupmode = 5,
                    Remarks = "Cashfree Payment Gateway",
                    DepBankBranch = request.Email + "/" + request.Mobile,
                    DepositeDate = DateTime.Today.ToString("dd/MM/yyyy"),
                    Status = "P",
                    UserBy = request.UserBy,
                    ServiceId = _cashfreeConfig.ServiceId,
                    TranRef = request.TranRef,
                    OrderId = request.OrderId,
                };
                long TopupId = await _partnerTopupRepo.PartnerTopupRequest(partnerTopupAddModel);
                request.TopupId = TopupId;
                return request;
            }
            catch (Exception ex)
            {
                throw new Exception("Error while processing topup request. Please try again", ex);
            }
        }

        public async Task<List<CashfreePendingStatusResult>> GetPendingCashfreeTxnStatus()
        {
            var pendingTxns = await _partnerTopupRepo.GetPgTxnForCashfree("P");
            var results = new List<CashfreePendingStatusResult>();

            foreach (var txn in pendingTxns)
            {
                var result = new CashfreePendingStatusResult { DbTransaction = txn };
                try
                {
                    result.CashfreePayment = await GetOrderStatusPayment(txn.OrderId);
                    if (result.CashfreePayment != null)
                    {
                        await CheckTxnNotify(txn.OrderId);
                    }
                }
                catch (Exception ex)
                {
                    result.ErrorMessage = ex.Message;
                }
                results.Add(result);
            }

            return results;
        }

        public async Task<CashfreeOrderPaymentItem?> GetOrderStatusPayment(string orderId)
        {
            var client = new HttpClient();
            var url = $"{_cashfreeConfig.BaseUrl}/pg/orders/{orderId}/payments";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("x-api-version", _cashfreeConfig.Vesrion);
            request.Headers.Add("x-client-id", _cashfreeConfig.ClientId);
            request.Headers.Add("x-client-secret", _cashfreeConfig.Secret);

            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var payments = JsonConvert.DeserializeObject<List<CashfreeOrderPaymentItem>>(json);

            if (payments == null) return null;
            return payments.FirstOrDefault(p => p.PaymentStatus?.Equals("SUCCESS", StringComparison.OrdinalIgnoreCase) == true);
        }

        public async Task CheckTxnNotify(string orderId)
        {
            var txnAPIDetails = await GetOrderStatusPayment(orderId);
            if (txnAPIDetails == null) return;

            var topRequest = new PartnerTopupFilterRequest
            {
                OrderId = txnAPIDetails.OrderId,
                AgencyId = _cashfreeConfig.AgencyId,
                Status = "P"
            };

            var topupDetails = (await _partnerTopupRepo.GetPartnerTopupAsync(topRequest)).FirstOrDefault();
            if (topupDetails == null) return;

            if (topupDetails.Amount == txnAPIDetails.OrderAmount)
            {
                var txnStatus = Enum.Parse<CashfreeTxnStatus>(txnAPIDetails.PaymentStatus);

                string status = txnStatus switch
                {
                    CashfreeTxnStatus.SUCCESS => "A",
                    CashfreeTxnStatus.PENDING or CashfreeTxnStatus.FLAGGED => "P",
                    _ => "X"
                };

                var partnerTopupAutoUpdateModel = new PartnerTopupAutoUpdateModel()
                {
                    TopupId = topupDetails.TopupId,
                    Amount = topupDetails.Amount,
                    TopupMode = 5,
                    BeneAccount = "",
                    DepositeBank = "",
                    TranRef = txnAPIDetails.CfPaymentId,
                    BankTxnNo = txnAPIDetails.BankReference,
                    Remarks = txnAPIDetails.PaymentMessage,
                    Status = status,
                    BeneBankName = txnAPIDetails.PaymentGroup,
                    DepositeDate = DateTime.Now.ToString("dd/MM/yyyy"),
                    UserBy = "AUTO",
                    Action = "U"
                };

                await _partnerTopupRepo.PartnerTopupAutoUpdate(partnerTopupAutoUpdateModel);
            }
            else
            {
                Globals.LogError($"Requested Amount - {txnAPIDetails.OrderAmount} doesn't match with Topup-{topupDetails.TopupId}", "CashfreePgService", "CheckTxnNotify", _appConfig.APILogFileName);
            }
        }

        public async Task<TxnNotifyResponse> TxnNotify(CashfreeWebhookVM txnDetails)
        {
            var response = new TxnNotifyResponse
            {
                Payment = txnDetails.Data
            };

            //-----------Validate Topup details--------------
            var topRequest = new PartnerTopupFilterRequest
            {
                OrderId = txnDetails.Data.Order.OrderId,
                AgencyId = _cashfreeConfig.AgencyId,
                Status = "P"
            };

            var topupDetails = (await _partnerTopupRepo.GetPartnerTopupAsync(topRequest)).FirstOrDefault();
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

                    if (txnDetails.Data.Payment.PaymentMethod.Card != null)
                    {
                        if (txnDetails.Data.Payment.PaymentMethod.Card.CardSubType == "B" || txnDetails.Data.Payment.PaymentMethod.Card.CardSubType == "C")
                        {
                            bankString = txnDetails.Data.Payment.PaymentMethod.Card.CardBankName + "/" + "Corporate " + txnDetails.Data.Payment.PaymentMethod.Card.CardNetwork + "/" + txnDetails.Data.Payment.PaymentMethod.Card.CardType;
                        }
                        else
                        {
                            bankString = txnDetails.Data.Payment.PaymentMethod.Card.CardBankName + "/" + txnDetails.Data.Payment.PaymentMethod.Card.CardNetwork + "/" + txnDetails.Data.Payment.PaymentMethod.Card.CardType;
                        }
                    }

                    var partnerTopupAutoUpdateModel = new PartnerTopupAutoUpdateModel()
                    {
                        TopupId = topupDetails.TopupId,
                        Amount = topupDetails.Amount,
                        TopupMode = 5,
                        BeneAccount = txnDetails.Data.Payment.PaymentMethod.Card?.CardNumber ?? "",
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

                    await _partnerTopupRepo.PartnerTopupAutoUpdate(partnerTopupAutoUpdateModel);

                    // Call Digilocker if payment is success
                    if (txnStatus == CashfreeTxnStatus.SUCCESS)
                    {
                        try
                        {
                            var digilockerRequest = new CreateDigilockerUrlRequest
                            {
                                CustomerId = txnDetails.Data.CustomerDetails?.CustomerId,
                                Mobile = txnDetails.Data.CustomerDetails?.CustomerPhone,
                                VerificationName = txnDetails.Data.CustomerDetails?.CustomerName // Verification of sender
                            };

                            response.DigiLocker = await CreateDigilockerUrl(digilockerRequest);
                            response.Message = "Payment successful and DigiLocker URL generated.";
                        }
                        catch (Exception ex)
                        {
                            Globals.LogError($"Error creating Digilocker URL: {ex.Message}", "CashfreePgService", "TxnNotify", _appConfig.APILogFileName);
                            response.Message = "Payment successful but DigiLocker URL generation failed.";
                        }
                    }
                }
                else
                {
                    Globals.LogError($"Requested Amount - {txnDetails.Data.Order.OrderAmount} doesn't match with Topup-{topupDetails.TopupId}", "CashfreePgService", "TxnNotify", _appConfig.APILogFileName);
                    response.Message = "Amount mismatch.";
                }
            }
            else
            {
                Globals.LogError($"Requested order - {txnDetails.Data.Order.OrderId} doesn't exist", "CashfreePgService", "TxnNotify", _appConfig.APILogFileName);
                response.Message = "Order not found.";
            }

            return response;
        }

        public async Task PaymentStausCheckCashFreeAsync()
        {
            Console.WriteLine("THis Chashfree service "); 
        }

        public async Task<DigilockerResponse> CreateDigilockerUrl(CreateDigilockerUrlRequest request)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Add("x-client-id", _cashfreeConfig.ClientId);
            client.DefaultRequestHeaders.Add("x-client-secret", _cashfreeConfig.Secret);

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, _cashfreeConfig.DigilockerUrl);
            httpRequest.Content = new StringContent(JsonConvert.SerializeObject(request), System.Text.Encoding.UTF8, "application/json");

            var response = await client.SendAsync(httpRequest);

            var result = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<DigilockerResponse>(result);
        }
    }
}
