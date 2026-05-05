using DigiSeva.Domain.Models.Pg.Cashfree;

namespace DigiSeva.Application.Interface.Pg
{
    public interface ICashfreePgService
    {
        Task<CashfreeInitiatePaymentResponse> InitiatePayment(CashfreeInitiatePaymentRequest model);
        Task<TxnNotifyResponse> TxnNotify(CashfreeWebhookVM txnDetails);

        Task PaymentStausCheckCashFreeAsync();

        Task<DigilockerResponse> CreateDigilockerUrl(CreateDigilockerUrlRequest request);
    }
}
