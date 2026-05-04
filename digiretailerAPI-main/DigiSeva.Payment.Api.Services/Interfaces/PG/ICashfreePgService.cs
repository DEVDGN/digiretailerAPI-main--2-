using DigiSeva.Payment.Api.Models.PG;
using DigiSeva.Payment.Api.Models.PG.Cashfree;

namespace DigiSeva.Payment.Api.Services.Interfaces.PG
{
    public interface ICashfreePgService
    {
        Task<InitiatePaymentBaseResponse> InitiatePayment(InitiatePaymentBaseRequest request);
        Task TxnNotify(CashfreeWebhookVM txnDetails);
    }
}
